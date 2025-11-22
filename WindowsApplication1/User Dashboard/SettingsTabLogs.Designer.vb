<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SettingsTabLogs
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
        Me.Label3 = New System.Windows.Forms.Label()
        Me.checkDateRange = New Guna.UI2.WinForms.Guna2CustomCheckBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpEndDate = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpStartDate = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.cmbStatus = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dgvLogs = New Guna.UI.WinForms.GunaDataGridView()
        Me.txtSearch = New Guna.UI.WinForms.GunaTextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.checkAutoLogUpdate = New Guna.UI2.WinForms.Guna2CustomCheckBox()
        Me.groupManageAcc.SuspendLayout()
        Me.Guna2GroupBox1.SuspendLayout()
        CType(Me.dgvLogs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'groupManageAcc
        '
        Me.groupManageAcc.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.groupManageAcc.BorderColor = System.Drawing.Color.Gainsboro
        Me.groupManageAcc.BorderRadius = 20
        Me.groupManageAcc.BorderThickness = 4
        Me.groupManageAcc.Controls.Add(Me.Label3)
        Me.groupManageAcc.Controls.Add(Me.checkDateRange)
        Me.groupManageAcc.Controls.Add(Me.Label5)
        Me.groupManageAcc.Controls.Add(Me.Label4)
        Me.groupManageAcc.Controls.Add(Me.dtpEndDate)
        Me.groupManageAcc.Controls.Add(Me.dtpStartDate)
        Me.groupManageAcc.Controls.Add(Me.cmbStatus)
        Me.groupManageAcc.Controls.Add(Me.Guna2GroupBox1)
        Me.groupManageAcc.Controls.Add(Me.txtSearch)
        Me.groupManageAcc.Controls.Add(Me.Label1)
        Me.groupManageAcc.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.groupManageAcc.FillColor = System.Drawing.Color.DarkGray
        Me.groupManageAcc.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupManageAcc.ForeColor = System.Drawing.Color.White
        Me.groupManageAcc.Location = New System.Drawing.Point(2, 9)
        Me.groupManageAcc.Name = "groupManageAcc"
        Me.groupManageAcc.ShadowDecoration.Parent = Me.groupManageAcc
        Me.groupManageAcc.Size = New System.Drawing.Size(587, 556)
        Me.groupManageAcc.TabIndex = 47
        Me.groupManageAcc.Text = "Action Logs"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(455, 85)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(111, 15)
        Me.Label3.TabIndex = 1011
        Me.Label3.Text = "Enable Date Range"
        '
        'checkDateRange
        '
        Me.checkDateRange.CheckedState.BorderColor = System.Drawing.Color.Maroon
        Me.checkDateRange.CheckedState.BorderRadius = 2
        Me.checkDateRange.CheckedState.BorderThickness = 0
        Me.checkDateRange.CheckedState.FillColor = System.Drawing.Color.Maroon
        Me.checkDateRange.CheckedState.Parent = Me.checkDateRange
        Me.checkDateRange.Location = New System.Drawing.Point(500, 102)
        Me.checkDateRange.Name = "checkDateRange"
        Me.checkDateRange.ShadowDecoration.Parent = Me.checkDateRange
        Me.checkDateRange.Size = New System.Drawing.Size(20, 20)
        Me.checkDateRange.TabIndex = 1010
        Me.checkDateRange.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.checkDateRange.UncheckedState.BorderRadius = 2
        Me.checkDateRange.UncheckedState.BorderThickness = 0
        Me.checkDateRange.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.checkDateRange.UncheckedState.Parent = Me.checkDateRange
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(18, 93)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 21)
        Me.Label5.TabIndex = 1009
        Me.Label5.Text = "Start:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.Label4.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(235, 93)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(43, 21)
        Me.Label4.TabIndex = 1008
        Me.Label4.Text = "End:"
        '
        'dtpEndDate
        '
        Me.dtpEndDate.BackColor = System.Drawing.Color.Transparent
        Me.dtpEndDate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.dtpEndDate.BorderColor = System.Drawing.Color.Black
        Me.dtpEndDate.BorderSize = 0
        Me.dtpEndDate.CustomFormat = Nothing
        Me.dtpEndDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpEndDate.Enabled = False
        Me.dtpEndDate.FocusedColor = System.Drawing.Color.White
        Me.dtpEndDate.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dtpEndDate.ForeColor = System.Drawing.Color.White
        Me.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpEndDate.Location = New System.Drawing.Point(282, 87)
        Me.dtpEndDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpEndDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dtpEndDate.OnHoverBorderColor = System.Drawing.Color.White
        Me.dtpEndDate.OnHoverForeColor = System.Drawing.Color.White
        Me.dtpEndDate.OnPressedColor = System.Drawing.Color.Black
        Me.dtpEndDate.Size = New System.Drawing.Size(156, 34)
        Me.dtpEndDate.TabIndex = 1007
        Me.dtpEndDate.Text = "10/1/2025"
        Me.dtpEndDate.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpStartDate
        '
        Me.dtpStartDate.BackColor = System.Drawing.Color.Transparent
        Me.dtpStartDate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.dtpStartDate.BorderColor = System.Drawing.Color.Black
        Me.dtpStartDate.BorderSize = 0
        Me.dtpStartDate.CustomFormat = Nothing
        Me.dtpStartDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpStartDate.Enabled = False
        Me.dtpStartDate.FocusedColor = System.Drawing.Color.White
        Me.dtpStartDate.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dtpStartDate.ForeColor = System.Drawing.Color.White
        Me.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpStartDate.Location = New System.Drawing.Point(74, 87)
        Me.dtpStartDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpStartDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dtpStartDate.OnHoverBorderColor = System.Drawing.Color.White
        Me.dtpStartDate.OnHoverForeColor = System.Drawing.Color.White
        Me.dtpStartDate.OnPressedColor = System.Drawing.Color.Black
        Me.dtpStartDate.Size = New System.Drawing.Size(156, 34)
        Me.dtpStartDate.TabIndex = 1005
        Me.dtpStartDate.Text = "10/1/2025"
        Me.dtpStartDate.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'cmbStatus
        '
        Me.cmbStatus.BackColor = System.Drawing.Color.Transparent
        Me.cmbStatus.BorderColor = System.Drawing.Color.Silver
        Me.cmbStatus.BorderRadius = 8
        Me.cmbStatus.BorderThickness = 2
        Me.cmbStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatus.FillColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.cmbStatus.FocusedColor = System.Drawing.Color.Empty
        Me.cmbStatus.FocusedState.Parent = Me.cmbStatus
        Me.cmbStatus.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatus.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.cmbStatus.FormattingEnabled = True
        Me.cmbStatus.HoverState.Parent = Me.cmbStatus
        Me.cmbStatus.ItemHeight = 30
        Me.cmbStatus.Items.AddRange(New Object() {"", "General", "Dashboard", "Vehicles", "Customers", "New Rental", "Return Vehicles", "Reports", "Settings", "Login", "Forgot Password"})
        Me.cmbStatus.ItemsAppearance.Parent = Me.cmbStatus
        Me.cmbStatus.Location = New System.Drawing.Point(444, 45)
        Me.cmbStatus.Name = "cmbStatus"
        Me.cmbStatus.ShadowDecoration.Parent = Me.cmbStatus
        Me.cmbStatus.Size = New System.Drawing.Size(132, 36)
        Me.cmbStatus.TabIndex = 57
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.Guna2GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox1.BorderColor = System.Drawing.Color.DarkGray
        Me.Guna2GroupBox1.BorderThickness = 0
        Me.Guna2GroupBox1.Controls.Add(Me.checkAutoLogUpdate)
        Me.Guna2GroupBox1.Controls.Add(Me.Label6)
        Me.Guna2GroupBox1.Controls.Add(Me.Label2)
        Me.Guna2GroupBox1.Controls.Add(Me.dgvLogs)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.CustomBorderThickness = New System.Windows.Forms.Padding(0, 10, 0, 10)
        Me.Guna2GroupBox1.FillColor = System.Drawing.Color.Gray
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(0, 127)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.Color = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.ShadowDecoration.Parent = Me.Guna2GroupBox1
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(587, 429)
        Me.Guna2GroupBox1.TabIndex = 50
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Gold
        Me.Label2.Location = New System.Drawing.Point(124, 15)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(453, 17)
        Me.Label2.TabIndex = 58
        Me.Label2.Text = "Note: Records user actions; oldest entries auto-deleted after 1,000 rows."
        '
        'dgvLogs
        '
        Me.dgvLogs.AllowUserToAddRows = False
        Me.dgvLogs.AllowUserToDeleteRows = False
        Me.dgvLogs.AllowUserToResizeColumns = False
        Me.dgvLogs.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.dgvLogs.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLogs.BackgroundColor = System.Drawing.Color.White
        Me.dgvLogs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLogs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLogs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(54, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvLogs.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvLogs.ColumnHeadersHeight = 24
        Me.dgvLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(215, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(121, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvLogs.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvLogs.EnableHeadersVisualStyles = False
        Me.dgvLogs.GridColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dgvLogs.Location = New System.Drawing.Point(23, 38)
        Me.dgvLogs.MultiSelect = False
        Me.dgvLogs.Name = "dgvLogs"
        Me.dgvLogs.ReadOnly = True
        Me.dgvLogs.RowHeadersVisible = False
        Me.dgvLogs.RowTemplate.Height = 35
        Me.dgvLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLogs.Size = New System.Drawing.Size(544, 374)
        Me.dgvLogs.TabIndex = 43
        Me.dgvLogs.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.Red
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvLogs.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvLogs.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dgvLogs.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.dgvLogs.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvLogs.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Arial", 11.0!, System.Drawing.FontStyle.Bold)
        Me.dgvLogs.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvLogs.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvLogs.ThemeStyle.HeaderStyle.Height = 24
        Me.dgvLogs.ThemeStyle.ReadOnly = True
        Me.dgvLogs.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.dgvLogs.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLogs.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Arial", 8.0!, System.Drawing.FontStyle.Bold)
        Me.dgvLogs.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvLogs.ThemeStyle.RowsStyle.Height = 35
        Me.dgvLogs.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(121, Byte), Integer))
        Me.dgvLogs.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'txtSearch
        '
        Me.txtSearch.BackColor = System.Drawing.Color.Transparent
        Me.txtSearch.BaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(216, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.txtSearch.BorderColor = System.Drawing.Color.Silver
        Me.txtSearch.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.txtSearch.FocusedBaseColor = System.Drawing.Color.White
        Me.txtSearch.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtSearch.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txtSearch.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSearch.ForeColor = System.Drawing.Color.Black
        Me.txtSearch.Location = New System.Drawing.Point(74, 45)
        Me.txtSearch.Name = "txtSearch"
        Me.txtSearch.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtSearch.Radius = 8
        Me.txtSearch.SelectedText = ""
        Me.txtSearch.Size = New System.Drawing.Size(364, 36)
        Me.txtSearch.TabIndex = 46
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(9, 52)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(65, 21)
        Me.Label1.TabIndex = 30
        Me.Label1.Text = "Search:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Segoe UI", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.White
        Me.Label6.Location = New System.Drawing.Point(4, 16)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(90, 17)
        Me.Label6.TabIndex = 59
        Me.Label6.Text = "Auto Update:"
        '
        'checkAutoLogUpdate
        '
        Me.checkAutoLogUpdate.Checked = True
        Me.checkAutoLogUpdate.CheckedState.BorderColor = System.Drawing.Color.Maroon
        Me.checkAutoLogUpdate.CheckedState.BorderRadius = 2
        Me.checkAutoLogUpdate.CheckedState.BorderThickness = 0
        Me.checkAutoLogUpdate.CheckedState.FillColor = System.Drawing.Color.Maroon
        Me.checkAutoLogUpdate.CheckedState.Parent = Me.checkAutoLogUpdate
        Me.checkAutoLogUpdate.CheckState = System.Windows.Forms.CheckState.Checked
        Me.checkAutoLogUpdate.Location = New System.Drawing.Point(96, 16)
        Me.checkAutoLogUpdate.Name = "checkAutoLogUpdate"
        Me.checkAutoLogUpdate.ShadowDecoration.Parent = Me.checkAutoLogUpdate
        Me.checkAutoLogUpdate.Size = New System.Drawing.Size(19, 18)
        Me.checkAutoLogUpdate.TabIndex = 1012
        Me.checkAutoLogUpdate.UncheckedState.BorderColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.checkAutoLogUpdate.UncheckedState.BorderRadius = 2
        Me.checkAutoLogUpdate.UncheckedState.BorderThickness = 0
        Me.checkAutoLogUpdate.UncheckedState.FillColor = System.Drawing.Color.FromArgb(CType(CType(125, Byte), Integer), CType(CType(137, Byte), Integer), CType(CType(149, Byte), Integer))
        Me.checkAutoLogUpdate.UncheckedState.Parent = Me.checkAutoLogUpdate
        '
        'SettingsTabLogs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(591, 577)
        Me.Controls.Add(Me.groupManageAcc)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "SettingsTabLogs"
        Me.Text = "SettingsTabLogs"
        Me.groupManageAcc.ResumeLayout(False)
        Me.groupManageAcc.PerformLayout()
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        CType(Me.dgvLogs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents groupManageAcc As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents dgvLogs As Guna.UI.WinForms.GunaDataGridView
    Friend WithEvents txtSearch As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbStatus As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents dtpEndDate As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpStartDate As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents checkDateRange As Guna.UI2.WinForms.Guna2CustomCheckBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents checkAutoLogUpdate As Guna.UI2.WinForms.Guna2CustomCheckBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
End Class
