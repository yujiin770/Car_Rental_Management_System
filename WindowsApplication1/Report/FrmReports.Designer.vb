<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmReports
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmReports))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.groupDocument = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.gunaPanel = New Guna.UI.WinForms.GunaPanel()
        Me.Guna2GroupBox1 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btnYearly = New Guna.UI.WinForms.GunaButton()
        Me.dtpEnd = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnMonthly = New Guna.UI.WinForms.GunaButton()
        Me.dtpStart = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.btnWeekly = New Guna.UI.WinForms.GunaButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btnDaily = New Guna.UI.WinForms.GunaButton()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.btnSelectReturnedRental = New Guna.UI.WinForms.GunaButton()
        Me.btnSelectNewRental = New Guna.UI.WinForms.GunaButton()
        Me.btnPrint = New Guna.UI.WinForms.GunaButton()
        Me.groupTableReport = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.lblMessage = New System.Windows.Forms.Label()
        Me.dgvReport = New Guna.UI2.WinForms.Guna2DataGridView()
        Me.GunaLinePanel1 = New Guna.UI.WinForms.GunaLinePanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GroupBox5 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2GroupBox6 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2DateTimePicker4 = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.GunaButton3 = New Guna.UI.WinForms.GunaButton()
        Me.Guna2ComboBox4 = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2GroupBox7 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2DateTimePicker5 = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.GunaButton4 = New Guna.UI.WinForms.GunaButton()
        Me.Guna2ComboBox5 = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.Guna2GroupBox8 = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.Guna2DateTimePicker6 = New Guna.UI2.WinForms.Guna2DateTimePicker()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.GunaButton5 = New Guna.UI.WinForms.GunaButton()
        Me.Guna2ComboBox6 = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.GunaLinePanel2 = New Guna.UI.WinForms.GunaLinePanel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.PrintDocument1 = New System.Drawing.Printing.PrintDocument()
        Me.PrintPreviewDialog1 = New System.Windows.Forms.PrintPreviewDialog()
        Me.DocumentReturned = New System.Drawing.Printing.PrintDocument()
        Me.DocumentNewRental = New System.Drawing.Printing.PrintDocument()
        Me.MainPanel.SuspendLayout()
        Me.groupDocument.SuspendLayout()
        Me.Guna2GroupBox1.SuspendLayout()
        Me.groupTableReport.SuspendLayout()
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2GradientPanel1.SuspendLayout()
        Me.Guna2GroupBox6.SuspendLayout()
        Me.Guna2GroupBox7.SuspendLayout()
        Me.Guna2GroupBox8.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.Controls.Add(Me.groupDocument)
        Me.MainPanel.Controls.Add(Me.Guna2GroupBox1)
        Me.MainPanel.Controls.Add(Me.btnPrint)
        Me.MainPanel.Controls.Add(Me.groupTableReport)
        Me.MainPanel.Controls.Add(Me.GunaLinePanel1)
        Me.MainPanel.Controls.Add(Me.Label1)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(286, -15)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1078, 854)
        Me.MainPanel.TabIndex = 3
        '
        'groupDocument
        '
        Me.groupDocument.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.groupDocument.BackColor = System.Drawing.Color.Transparent
        Me.groupDocument.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.groupDocument.BorderRadius = 20
        Me.groupDocument.BorderThickness = 4
        Me.groupDocument.Controls.Add(Me.gunaPanel)
        Me.groupDocument.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.groupDocument.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.groupDocument.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupDocument.ForeColor = System.Drawing.Color.White
        Me.groupDocument.Location = New System.Drawing.Point(698, 105)
        Me.groupDocument.Name = "groupDocument"
        Me.groupDocument.ShadowDecoration.Parent = Me.groupDocument
        Me.groupDocument.Size = New System.Drawing.Size(377, 687)
        Me.groupDocument.TabIndex = 43
        Me.groupDocument.Text = "Sample Receipt"
        '
        'gunaPanel
        '
        Me.gunaPanel.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.gunaPanel.Location = New System.Drawing.Point(0, 40)
        Me.gunaPanel.Name = "gunaPanel"
        Me.gunaPanel.Size = New System.Drawing.Size(377, 647)
        Me.gunaPanel.TabIndex = 0
        '
        'Guna2GroupBox1
        '
        Me.Guna2GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox1.BorderRadius = 20
        Me.Guna2GroupBox1.BorderThickness = 4
        Me.Guna2GroupBox1.Controls.Add(Me.Label3)
        Me.Guna2GroupBox1.Controls.Add(Me.btnYearly)
        Me.Guna2GroupBox1.Controls.Add(Me.dtpEnd)
        Me.Guna2GroupBox1.Controls.Add(Me.Label2)
        Me.Guna2GroupBox1.Controls.Add(Me.btnMonthly)
        Me.Guna2GroupBox1.Controls.Add(Me.dtpStart)
        Me.Guna2GroupBox1.Controls.Add(Me.btnWeekly)
        Me.Guna2GroupBox1.Controls.Add(Me.Label5)
        Me.Guna2GroupBox1.Controls.Add(Me.btnDaily)
        Me.Guna2GroupBox1.Controls.Add(Me.Label6)
        Me.Guna2GroupBox1.Controls.Add(Me.btnSelectReturnedRental)
        Me.Guna2GroupBox1.Controls.Add(Me.btnSelectNewRental)
        Me.Guna2GroupBox1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox1.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox1.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox1.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox1.Location = New System.Drawing.Point(28, 105)
        Me.Guna2GroupBox1.Name = "Guna2GroupBox1"
        Me.Guna2GroupBox1.ShadowDecoration.Parent = Me.Guna2GroupBox1
        Me.Guna2GroupBox1.Size = New System.Drawing.Size(664, 273)
        Me.Guna2GroupBox1.TabIndex = 1007
        Me.Guna2GroupBox1.Text = "Rental & Revenue Reports"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.Label3.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Black
        Me.Label3.Location = New System.Drawing.Point(463, 128)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(149, 23)
        Me.Label3.TabIndex = 1008
        Me.Label3.Text = "Receipt Report"
        '
        'btnYearly
        '
        Me.btnYearly.Animated = True
        Me.btnYearly.AnimationHoverSpeed = 1.0!
        Me.btnYearly.AnimationSpeed = 0.05!
        Me.btnYearly.BackColor = System.Drawing.Color.Transparent
        Me.btnYearly.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnYearly.BorderColor = System.Drawing.Color.Black
        Me.btnYearly.BorderSize = 2
        Me.btnYearly.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnYearly.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnYearly.FocusedColor = System.Drawing.Color.Empty
        Me.btnYearly.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnYearly.ForeColor = System.Drawing.Color.White
        Me.btnYearly.Image = Nothing
        Me.btnYearly.ImageOffsetX = 40
        Me.btnYearly.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnYearly.Location = New System.Drawing.Point(324, 219)
        Me.btnYearly.Name = "btnYearly"
        Me.btnYearly.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnYearly.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnYearly.OnHoverForeColor = System.Drawing.Color.White
        Me.btnYearly.OnHoverImage = Nothing
        Me.btnYearly.OnPressedColor = System.Drawing.Color.Black
        Me.btnYearly.Radius = 8
        Me.btnYearly.Size = New System.Drawing.Size(93, 39)
        Me.btnYearly.TabIndex = 71
        Me.btnYearly.Text = "YEARLY"
        Me.btnYearly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnYearly.TextOffsetX = 30
        '
        'dtpEnd
        '
        Me.dtpEnd.BackColor = System.Drawing.Color.Transparent
        Me.dtpEnd.BaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dtpEnd.BorderColor = System.Drawing.Color.Black
        Me.dtpEnd.BorderSize = 0
        Me.dtpEnd.CustomFormat = Nothing
        Me.dtpEnd.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpEnd.FocusedColor = System.Drawing.Color.White
        Me.dtpEnd.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dtpEnd.ForeColor = System.Drawing.Color.Black
        Me.dtpEnd.Location = New System.Drawing.Point(100, 154)
        Me.dtpEnd.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpEnd.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.OnHoverBaseColor = System.Drawing.Color.OrangeRed
        Me.dtpEnd.OnHoverBorderColor = System.Drawing.Color.White
        Me.dtpEnd.OnHoverForeColor = System.Drawing.Color.White
        Me.dtpEnd.OnPressedColor = System.Drawing.Color.Black
        Me.dtpEnd.Size = New System.Drawing.Size(265, 34)
        Me.dtpEnd.TabIndex = 1006
        Me.dtpEnd.Text = "Saturday, January 1, 2000"
        Me.dtpEnd.Value = New Date(2000, 1, 1, 0, 0, 0, 0)
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.Label2.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Black
        Me.Label2.Location = New System.Drawing.Point(27, 193)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(160, 23)
        Me.Label2.TabIndex = 65
        Me.Label2.Text = "Revenue Report"
        '
        'btnMonthly
        '
        Me.btnMonthly.Animated = True
        Me.btnMonthly.AnimationHoverSpeed = 1.0!
        Me.btnMonthly.AnimationSpeed = 0.05!
        Me.btnMonthly.BackColor = System.Drawing.Color.Transparent
        Me.btnMonthly.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnMonthly.BorderColor = System.Drawing.Color.Black
        Me.btnMonthly.BorderSize = 2
        Me.btnMonthly.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMonthly.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnMonthly.FocusedColor = System.Drawing.Color.Empty
        Me.btnMonthly.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMonthly.ForeColor = System.Drawing.Color.White
        Me.btnMonthly.Image = Nothing
        Me.btnMonthly.ImageOffsetX = 40
        Me.btnMonthly.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnMonthly.Location = New System.Drawing.Point(225, 219)
        Me.btnMonthly.Name = "btnMonthly"
        Me.btnMonthly.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnMonthly.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnMonthly.OnHoverForeColor = System.Drawing.Color.White
        Me.btnMonthly.OnHoverImage = Nothing
        Me.btnMonthly.OnPressedColor = System.Drawing.Color.Black
        Me.btnMonthly.Radius = 8
        Me.btnMonthly.Size = New System.Drawing.Size(93, 39)
        Me.btnMonthly.TabIndex = 70
        Me.btnMonthly.Text = "MONTHLY"
        Me.btnMonthly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnMonthly.TextOffsetX = 30
        '
        'dtpStart
        '
        Me.dtpStart.BackColor = System.Drawing.Color.Transparent
        Me.dtpStart.BaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dtpStart.BorderColor = System.Drawing.Color.Black
        Me.dtpStart.BorderSize = 0
        Me.dtpStart.CustomFormat = Nothing
        Me.dtpStart.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpStart.FocusedColor = System.Drawing.Color.White
        Me.dtpStart.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dtpStart.ForeColor = System.Drawing.Color.Black
        Me.dtpStart.Location = New System.Drawing.Point(100, 81)
        Me.dtpStart.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpStart.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.OnHoverBaseColor = System.Drawing.Color.OrangeRed
        Me.dtpStart.OnHoverBorderColor = System.Drawing.Color.White
        Me.dtpStart.OnHoverForeColor = System.Drawing.Color.White
        Me.dtpStart.OnPressedColor = System.Drawing.Color.Black
        Me.dtpStart.Size = New System.Drawing.Size(265, 34)
        Me.dtpStart.TabIndex = 1005
        Me.dtpStart.Text = "Saturday, January 1, 2000"
        Me.dtpStart.Value = New Date(2000, 1, 1, 0, 0, 0, 0)
        '
        'btnWeekly
        '
        Me.btnWeekly.Animated = True
        Me.btnWeekly.AnimationHoverSpeed = 1.0!
        Me.btnWeekly.AnimationSpeed = 0.05!
        Me.btnWeekly.BackColor = System.Drawing.Color.Transparent
        Me.btnWeekly.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnWeekly.BorderColor = System.Drawing.Color.Black
        Me.btnWeekly.BorderSize = 2
        Me.btnWeekly.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnWeekly.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnWeekly.FocusedColor = System.Drawing.Color.Empty
        Me.btnWeekly.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWeekly.ForeColor = System.Drawing.Color.White
        Me.btnWeekly.Image = Nothing
        Me.btnWeekly.ImageOffsetX = 40
        Me.btnWeekly.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnWeekly.Location = New System.Drawing.Point(126, 219)
        Me.btnWeekly.Name = "btnWeekly"
        Me.btnWeekly.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnWeekly.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnWeekly.OnHoverForeColor = System.Drawing.Color.White
        Me.btnWeekly.OnHoverImage = Nothing
        Me.btnWeekly.OnPressedColor = System.Drawing.Color.Black
        Me.btnWeekly.Radius = 8
        Me.btnWeekly.Size = New System.Drawing.Size(93, 39)
        Me.btnWeekly.TabIndex = 69
        Me.btnWeekly.Text = "WEEKLY"
        Me.btnWeekly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnWeekly.TextOffsetX = 30
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.Label5.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Black
        Me.Label5.Location = New System.Drawing.Point(96, 128)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(112, 23)
        Me.Label5.TabIndex = 75
        Me.Label5.Text = "End Range"
        '
        'btnDaily
        '
        Me.btnDaily.Animated = True
        Me.btnDaily.AnimationHoverSpeed = 1.0!
        Me.btnDaily.AnimationSpeed = 0.05!
        Me.btnDaily.BackColor = System.Drawing.Color.Transparent
        Me.btnDaily.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnDaily.BorderColor = System.Drawing.Color.Black
        Me.btnDaily.BorderSize = 2
        Me.btnDaily.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDaily.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnDaily.FocusedColor = System.Drawing.Color.Empty
        Me.btnDaily.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDaily.ForeColor = System.Drawing.Color.White
        Me.btnDaily.Image = Nothing
        Me.btnDaily.ImageOffsetX = 40
        Me.btnDaily.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnDaily.Location = New System.Drawing.Point(27, 219)
        Me.btnDaily.Name = "btnDaily"
        Me.btnDaily.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnDaily.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnDaily.OnHoverForeColor = System.Drawing.Color.White
        Me.btnDaily.OnHoverImage = Nothing
        Me.btnDaily.OnPressedColor = System.Drawing.Color.Black
        Me.btnDaily.Radius = 8
        Me.btnDaily.Size = New System.Drawing.Size(93, 39)
        Me.btnDaily.TabIndex = 68
        Me.btnDaily.Text = "DAILY"
        Me.btnDaily.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnDaily.TextOffsetX = 30
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.Transparent
        Me.Label6.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.Black
        Me.Label6.Location = New System.Drawing.Point(96, 55)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(119, 23)
        Me.Label6.TabIndex = 73
        Me.Label6.Text = "Start Range"
        '
        'btnSelectReturnedRental
        '
        Me.btnSelectReturnedRental.Animated = True
        Me.btnSelectReturnedRental.AnimationHoverSpeed = 1.0!
        Me.btnSelectReturnedRental.AnimationSpeed = 0.05!
        Me.btnSelectReturnedRental.BackColor = System.Drawing.Color.Transparent
        Me.btnSelectReturnedRental.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSelectReturnedRental.BorderColor = System.Drawing.Color.Black
        Me.btnSelectReturnedRental.BorderSize = 2
        Me.btnSelectReturnedRental.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectReturnedRental.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnSelectReturnedRental.FocusedColor = System.Drawing.Color.Empty
        Me.btnSelectReturnedRental.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectReturnedRental.ForeColor = System.Drawing.Color.White
        Me.btnSelectReturnedRental.Image = Nothing
        Me.btnSelectReturnedRental.ImageOffsetX = 40
        Me.btnSelectReturnedRental.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnSelectReturnedRental.Location = New System.Drawing.Point(467, 164)
        Me.btnSelectReturnedRental.Name = "btnSelectReturnedRental"
        Me.btnSelectReturnedRental.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSelectReturnedRental.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSelectReturnedRental.OnHoverForeColor = System.Drawing.Color.White
        Me.btnSelectReturnedRental.OnHoverImage = Nothing
        Me.btnSelectReturnedRental.OnPressedColor = System.Drawing.Color.Black
        Me.btnSelectReturnedRental.Radius = 8
        Me.btnSelectReturnedRental.Size = New System.Drawing.Size(164, 39)
        Me.btnSelectReturnedRental.TabIndex = 71
        Me.btnSelectReturnedRental.Text = "RETURNED RENTAL"
        Me.btnSelectReturnedRental.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnSelectReturnedRental.TextOffsetX = 30
        '
        'btnSelectNewRental
        '
        Me.btnSelectNewRental.Animated = True
        Me.btnSelectNewRental.AnimationHoverSpeed = 1.0!
        Me.btnSelectNewRental.AnimationSpeed = 0.05!
        Me.btnSelectNewRental.BackColor = System.Drawing.Color.Transparent
        Me.btnSelectNewRental.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSelectNewRental.BorderColor = System.Drawing.Color.Black
        Me.btnSelectNewRental.BorderSize = 2
        Me.btnSelectNewRental.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSelectNewRental.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnSelectNewRental.FocusedColor = System.Drawing.Color.Empty
        Me.btnSelectNewRental.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSelectNewRental.ForeColor = System.Drawing.Color.White
        Me.btnSelectNewRental.Image = Nothing
        Me.btnSelectNewRental.ImageOffsetX = 40
        Me.btnSelectNewRental.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnSelectNewRental.Location = New System.Drawing.Point(467, 219)
        Me.btnSelectNewRental.Name = "btnSelectNewRental"
        Me.btnSelectNewRental.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSelectNewRental.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnSelectNewRental.OnHoverForeColor = System.Drawing.Color.White
        Me.btnSelectNewRental.OnHoverImage = Nothing
        Me.btnSelectNewRental.OnPressedColor = System.Drawing.Color.Black
        Me.btnSelectNewRental.Radius = 8
        Me.btnSelectNewRental.Size = New System.Drawing.Size(164, 39)
        Me.btnSelectNewRental.TabIndex = 69
        Me.btnSelectNewRental.Text = "NEW RENTAL"
        Me.btnSelectNewRental.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnSelectNewRental.TextOffsetX = 30
        '
        'btnPrint
        '
        Me.btnPrint.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnPrint.Animated = True
        Me.btnPrint.AnimationHoverSpeed = 1.0!
        Me.btnPrint.AnimationSpeed = 0.05!
        Me.btnPrint.BackColor = System.Drawing.Color.Transparent
        Me.btnPrint.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnPrint.BorderColor = System.Drawing.Color.Black
        Me.btnPrint.BorderSize = 2
        Me.btnPrint.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnPrint.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnPrint.FocusedColor = System.Drawing.Color.Empty
        Me.btnPrint.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.ForeColor = System.Drawing.Color.White
        Me.btnPrint.Image = Nothing
        Me.btnPrint.ImageOffsetX = 40
        Me.btnPrint.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnPrint.Location = New System.Drawing.Point(872, 26)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnPrint.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnPrint.OnHoverForeColor = System.Drawing.Color.White
        Me.btnPrint.OnHoverImage = Nothing
        Me.btnPrint.OnPressedColor = System.Drawing.Color.Black
        Me.btnPrint.Radius = 8
        Me.btnPrint.Size = New System.Drawing.Size(188, 39)
        Me.btnPrint.TabIndex = 77
        Me.btnPrint.Text = "Print the current table"
        Me.btnPrint.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnPrint.TextOffsetX = 30
        '
        'groupTableReport
        '
        Me.groupTableReport.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.groupTableReport.BackColor = System.Drawing.Color.Transparent
        Me.groupTableReport.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.groupTableReport.BorderRadius = 20
        Me.groupTableReport.BorderThickness = 4
        Me.groupTableReport.Controls.Add(Me.lblMessage)
        Me.groupTableReport.Controls.Add(Me.dgvReport)
        Me.groupTableReport.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.groupTableReport.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.groupTableReport.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupTableReport.ForeColor = System.Drawing.Color.White
        Me.groupTableReport.Location = New System.Drawing.Point(20, 394)
        Me.groupTableReport.Name = "groupTableReport"
        Me.groupTableReport.ShadowDecoration.Parent = Me.groupTableReport
        Me.groupTableReport.Size = New System.Drawing.Size(672, 398)
        Me.groupTableReport.TabIndex = 41
        Me.groupTableReport.Text = "Table Report"
        '
        'lblMessage
        '
        Me.lblMessage.BackColor = System.Drawing.Color.Transparent
        Me.lblMessage.Font = New System.Drawing.Font("Arial", 24.0!, System.Drawing.FontStyle.Bold)
        Me.lblMessage.ForeColor = System.Drawing.Color.Black
        Me.lblMessage.Location = New System.Drawing.Point(32, 148)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(607, 129)
        Me.lblMessage.TabIndex = 42
        Me.lblMessage.Text = "No records available. Please select a different date range."
        Me.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'dgvReport
        '
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.dgvReport.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvReport.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvReport.BackgroundColor = System.Drawing.Color.White
        Me.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvReport.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvReport.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(54, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvReport.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvReport.ColumnHeadersHeight = 30
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(215, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(121, Byte), Integer))
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvReport.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvReport.EnableHeadersVisualStyles = False
        Me.dgvReport.GridColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dgvReport.Location = New System.Drawing.Point(11, 52)
        Me.dgvReport.Name = "dgvReport"
        Me.dgvReport.ReadOnly = True
        Me.dgvReport.RowHeadersVisible = False
        Me.dgvReport.RowTemplate.Height = 35
        Me.dgvReport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReport.Size = New System.Drawing.Size(649, 330)
        Me.dgvReport.TabIndex = 0
        Me.dgvReport.Theme = Guna.UI2.WinForms.Enums.DataGridViewPresetThemes.Red
        Me.dgvReport.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(195, Byte), Integer))
        Me.dgvReport.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvReport.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvReport.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvReport.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvReport.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvReport.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(189, Byte), Integer), CType(CType(184, Byte), Integer))
        Me.dgvReport.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.dgvReport.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvReport.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dgvReport.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvReport.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvReport.ThemeStyle.HeaderStyle.Height = 30
        Me.dgvReport.ThemeStyle.ReadOnly = True
        Me.dgvReport.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(252, Byte), Integer), CType(CType(217, Byte), Integer), CType(CType(215, Byte), Integer))
        Me.dgvReport.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvReport.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Arial", 10.0!, System.Drawing.FontStyle.Bold)
        Me.dgvReport.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvReport.ThemeStyle.RowsStyle.Height = 35
        Me.dgvReport.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(129, Byte), Integer), CType(CType(121, Byte), Integer))
        Me.dgvReport.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'GunaLinePanel1
        '
        Me.GunaLinePanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaLinePanel1.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel1.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel1.Location = New System.Drawing.Point(20, 84)
        Me.GunaLinePanel1.Name = "GunaLinePanel1"
        Me.GunaLinePanel1.Size = New System.Drawing.Size(1040, 4)
        Me.GunaLinePanel1.TabIndex = 10
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial", 30.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(23, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(213, 46)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "REPORTS"
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.Guna2GradientPanel1.Controls.Add(Me.Guna2GroupBox5)
        Me.Guna2GradientPanel1.Controls.Add(Me.Guna2GroupBox6)
        Me.Guna2GradientPanel1.Controls.Add(Me.Guna2GroupBox7)
        Me.Guna2GradientPanel1.Controls.Add(Me.Guna2GroupBox8)
        Me.Guna2GradientPanel1.Controls.Add(Me.GunaLinePanel2)
        Me.Guna2GradientPanel1.Controls.Add(Me.Label14)
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(186, 783)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(1078, 854)
        Me.Guna2GradientPanel1.TabIndex = 42
        '
        'Guna2GroupBox5
        '
        Me.Guna2GroupBox5.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GroupBox5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox5.BorderRadius = 20
        Me.Guna2GroupBox5.BorderThickness = 4
        Me.Guna2GroupBox5.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox5.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox5.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox5.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox5.Location = New System.Drawing.Point(20, 465)
        Me.Guna2GroupBox5.Name = "Guna2GroupBox5"
        Me.Guna2GroupBox5.ShadowDecoration.Parent = Me.Guna2GroupBox5
        Me.Guna2GroupBox5.Size = New System.Drawing.Size(1040, 327)
        Me.Guna2GroupBox5.TabIndex = 41
        Me.Guna2GroupBox5.Text = "Recently Reports"
        '
        'Guna2GroupBox6
        '
        Me.Guna2GroupBox6.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GroupBox6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox6.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox6.BorderRadius = 20
        Me.Guna2GroupBox6.BorderThickness = 4
        Me.Guna2GroupBox6.Controls.Add(Me.Guna2DateTimePicker4)
        Me.Guna2GroupBox6.Controls.Add(Me.Label8)
        Me.Guna2GroupBox6.Controls.Add(Me.Label9)
        Me.Guna2GroupBox6.Controls.Add(Me.GunaButton3)
        Me.Guna2GroupBox6.Controls.Add(Me.Guna2ComboBox4)
        Me.Guna2GroupBox6.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox6.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox6.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox6.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox6.Location = New System.Drawing.Point(727, 105)
        Me.Guna2GroupBox6.Name = "Guna2GroupBox6"
        Me.Guna2GroupBox6.ShadowDecoration.Parent = Me.Guna2GroupBox6
        Me.Guna2GroupBox6.Size = New System.Drawing.Size(337, 342)
        Me.Guna2GroupBox6.TabIndex = 40
        Me.Guna2GroupBox6.Text = "Vehicle Report"
        '
        'Guna2DateTimePicker4
        '
        Me.Guna2DateTimePicker4.CheckedState.Parent = Me.Guna2DateTimePicker4
        Me.Guna2DateTimePicker4.FillColor = System.Drawing.Color.Transparent
        Me.Guna2DateTimePicker4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2DateTimePicker4.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.Guna2DateTimePicker4.HoverState.Parent = Me.Guna2DateTimePicker4
        Me.Guna2DateTimePicker4.Location = New System.Drawing.Point(11, 197)
        Me.Guna2DateTimePicker4.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.Guna2DateTimePicker4.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.Guna2DateTimePicker4.Name = "Guna2DateTimePicker4"
        Me.Guna2DateTimePicker4.ShadowDecoration.Parent = Me.Guna2DateTimePicker4
        Me.Guna2DateTimePicker4.Size = New System.Drawing.Size(288, 44)
        Me.Guna2DateTimePicker4.TabIndex = 67
        Me.Guna2DateTimePicker4.Value = New Date(2025, 8, 29, 14, 28, 58, 518)
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.Transparent
        Me.Label8.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Black
        Me.Label8.Location = New System.Drawing.Point(3, 171)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(134, 23)
        Me.Label8.TabIndex = 66
        Me.Label8.Text = "Report Types"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.Transparent
        Me.Label9.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Black
        Me.Label9.Location = New System.Drawing.Point(7, 74)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(150, 23)
        Me.Label9.TabIndex = 65
        Me.Label9.Text = "Search Vehicle"
        '
        'GunaButton3
        '
        Me.GunaButton3.Animated = True
        Me.GunaButton3.AnimationHoverSpeed = 1.0!
        Me.GunaButton3.AnimationSpeed = 0.05!
        Me.GunaButton3.BackColor = System.Drawing.Color.Transparent
        Me.GunaButton3.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton3.BorderColor = System.Drawing.Color.Black
        Me.GunaButton3.BorderSize = 2
        Me.GunaButton3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaButton3.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton3.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton3.ForeColor = System.Drawing.Color.White
        Me.GunaButton3.Image = Nothing
        Me.GunaButton3.ImageOffsetX = 40
        Me.GunaButton3.ImageSize = New System.Drawing.Size(25, 25)
        Me.GunaButton3.Location = New System.Drawing.Point(108, 286)
        Me.GunaButton3.Name = "GunaButton3"
        Me.GunaButton3.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton3.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton3.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton3.OnHoverImage = Nothing
        Me.GunaButton3.OnPressedColor = System.Drawing.Color.Black
        Me.GunaButton3.Radius = 8
        Me.GunaButton3.Size = New System.Drawing.Size(210, 39)
        Me.GunaButton3.TabIndex = 64
        Me.GunaButton3.Text = "Generate Reports"
        Me.GunaButton3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GunaButton3.TextOffsetX = 30
        '
        'Guna2ComboBox4
        '
        Me.Guna2ComboBox4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ComboBox4.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Guna2ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Guna2ComboBox4.FocusedColor = System.Drawing.Color.Empty
        Me.Guna2ComboBox4.FocusedState.Parent = Me.Guna2ComboBox4
        Me.Guna2ComboBox4.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Guna2ComboBox4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.Guna2ComboBox4.FormattingEnabled = True
        Me.Guna2ComboBox4.HoverState.Parent = Me.Guna2ComboBox4
        Me.Guna2ComboBox4.ItemHeight = 30
        Me.Guna2ComboBox4.ItemsAppearance.Parent = Me.Guna2ComboBox4
        Me.Guna2ComboBox4.Location = New System.Drawing.Point(11, 100)
        Me.Guna2ComboBox4.Name = "Guna2ComboBox4"
        Me.Guna2ComboBox4.ShadowDecoration.Parent = Me.Guna2ComboBox4
        Me.Guna2ComboBox4.Size = New System.Drawing.Size(288, 36)
        Me.Guna2ComboBox4.TabIndex = 12
        '
        'Guna2GroupBox7
        '
        Me.Guna2GroupBox7.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.Guna2GroupBox7.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox7.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox7.BorderRadius = 20
        Me.Guna2GroupBox7.BorderThickness = 4
        Me.Guna2GroupBox7.Controls.Add(Me.Guna2DateTimePicker5)
        Me.Guna2GroupBox7.Controls.Add(Me.Label10)
        Me.Guna2GroupBox7.Controls.Add(Me.Label11)
        Me.Guna2GroupBox7.Controls.Add(Me.GunaButton4)
        Me.Guna2GroupBox7.Controls.Add(Me.Guna2ComboBox5)
        Me.Guna2GroupBox7.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox7.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox7.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox7.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox7.Location = New System.Drawing.Point(373, 105)
        Me.Guna2GroupBox7.Name = "Guna2GroupBox7"
        Me.Guna2GroupBox7.ShadowDecoration.Parent = Me.Guna2GroupBox7
        Me.Guna2GroupBox7.Size = New System.Drawing.Size(337, 342)
        Me.Guna2GroupBox7.TabIndex = 39
        Me.Guna2GroupBox7.Text = "Customer Report"
        '
        'Guna2DateTimePicker5
        '
        Me.Guna2DateTimePicker5.CheckedState.Parent = Me.Guna2DateTimePicker5
        Me.Guna2DateTimePicker5.FillColor = System.Drawing.Color.Transparent
        Me.Guna2DateTimePicker5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2DateTimePicker5.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.Guna2DateTimePicker5.HoverState.Parent = Me.Guna2DateTimePicker5
        Me.Guna2DateTimePicker5.Location = New System.Drawing.Point(11, 197)
        Me.Guna2DateTimePicker5.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.Guna2DateTimePicker5.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.Guna2DateTimePicker5.Name = "Guna2DateTimePicker5"
        Me.Guna2DateTimePicker5.ShadowDecoration.Parent = Me.Guna2DateTimePicker5
        Me.Guna2DateTimePicker5.Size = New System.Drawing.Size(288, 44)
        Me.Guna2DateTimePicker5.TabIndex = 67
        Me.Guna2DateTimePicker5.Value = New Date(2025, 8, 29, 14, 28, 58, 518)
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.BackColor = System.Drawing.Color.Transparent
        Me.Label10.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.Black
        Me.Label10.Location = New System.Drawing.Point(3, 171)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(117, 23)
        Me.Label10.TabIndex = 66
        Me.Label10.Text = "Date Range"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.BackColor = System.Drawing.Color.Transparent
        Me.Label11.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Black
        Me.Label11.Location = New System.Drawing.Point(7, 74)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(173, 23)
        Me.Label11.TabIndex = 65
        Me.Label11.Text = "Search Customer"
        '
        'GunaButton4
        '
        Me.GunaButton4.Animated = True
        Me.GunaButton4.AnimationHoverSpeed = 1.0!
        Me.GunaButton4.AnimationSpeed = 0.05!
        Me.GunaButton4.BackColor = System.Drawing.Color.Transparent
        Me.GunaButton4.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton4.BorderColor = System.Drawing.Color.Black
        Me.GunaButton4.BorderSize = 2
        Me.GunaButton4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaButton4.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton4.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton4.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton4.ForeColor = System.Drawing.Color.White
        Me.GunaButton4.Image = Nothing
        Me.GunaButton4.ImageOffsetX = 40
        Me.GunaButton4.ImageSize = New System.Drawing.Size(25, 25)
        Me.GunaButton4.Location = New System.Drawing.Point(108, 286)
        Me.GunaButton4.Name = "GunaButton4"
        Me.GunaButton4.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton4.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton4.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton4.OnHoverImage = Nothing
        Me.GunaButton4.OnPressedColor = System.Drawing.Color.Black
        Me.GunaButton4.Radius = 8
        Me.GunaButton4.Size = New System.Drawing.Size(210, 39)
        Me.GunaButton4.TabIndex = 64
        Me.GunaButton4.Text = "Generate Reports"
        Me.GunaButton4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GunaButton4.TextOffsetX = 30
        '
        'Guna2ComboBox5
        '
        Me.Guna2ComboBox5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ComboBox5.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Guna2ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Guna2ComboBox5.FocusedColor = System.Drawing.Color.Empty
        Me.Guna2ComboBox5.FocusedState.Parent = Me.Guna2ComboBox5
        Me.Guna2ComboBox5.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Guna2ComboBox5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.Guna2ComboBox5.FormattingEnabled = True
        Me.Guna2ComboBox5.HoverState.Parent = Me.Guna2ComboBox5
        Me.Guna2ComboBox5.ItemHeight = 30
        Me.Guna2ComboBox5.ItemsAppearance.Parent = Me.Guna2ComboBox5
        Me.Guna2ComboBox5.Location = New System.Drawing.Point(11, 100)
        Me.Guna2ComboBox5.Name = "Guna2ComboBox5"
        Me.Guna2ComboBox5.ShadowDecoration.Parent = Me.Guna2ComboBox5
        Me.Guna2ComboBox5.Size = New System.Drawing.Size(288, 36)
        Me.Guna2ComboBox5.TabIndex = 12
        '
        'Guna2GroupBox8
        '
        Me.Guna2GroupBox8.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GroupBox8.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox8.BorderRadius = 20
        Me.Guna2GroupBox8.BorderThickness = 4
        Me.Guna2GroupBox8.Controls.Add(Me.Guna2DateTimePicker6)
        Me.Guna2GroupBox8.Controls.Add(Me.Label12)
        Me.Guna2GroupBox8.Controls.Add(Me.Label13)
        Me.Guna2GroupBox8.Controls.Add(Me.GunaButton5)
        Me.Guna2GroupBox8.Controls.Add(Me.Guna2ComboBox6)
        Me.Guna2GroupBox8.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GroupBox8.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GroupBox8.Font = New System.Drawing.Font("Arial", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Guna2GroupBox8.ForeColor = System.Drawing.Color.White
        Me.Guna2GroupBox8.Location = New System.Drawing.Point(20, 105)
        Me.Guna2GroupBox8.Name = "Guna2GroupBox8"
        Me.Guna2GroupBox8.ShadowDecoration.Parent = Me.Guna2GroupBox8
        Me.Guna2GroupBox8.Size = New System.Drawing.Size(337, 342)
        Me.Guna2GroupBox8.TabIndex = 37
        Me.Guna2GroupBox8.Text = "Rental Report"
        '
        'Guna2DateTimePicker6
        '
        Me.Guna2DateTimePicker6.CheckedState.Parent = Me.Guna2DateTimePicker6
        Me.Guna2DateTimePicker6.FillColor = System.Drawing.Color.Transparent
        Me.Guna2DateTimePicker6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2DateTimePicker6.Format = System.Windows.Forms.DateTimePickerFormat.[Long]
        Me.Guna2DateTimePicker6.HoverState.Parent = Me.Guna2DateTimePicker6
        Me.Guna2DateTimePicker6.Location = New System.Drawing.Point(11, 197)
        Me.Guna2DateTimePicker6.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.Guna2DateTimePicker6.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.Guna2DateTimePicker6.Name = "Guna2DateTimePicker6"
        Me.Guna2DateTimePicker6.ShadowDecoration.Parent = Me.Guna2DateTimePicker6
        Me.Guna2DateTimePicker6.Size = New System.Drawing.Size(288, 44)
        Me.Guna2DateTimePicker6.TabIndex = 67
        Me.Guna2DateTimePicker6.Value = New Date(2025, 8, 29, 14, 28, 58, 518)
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.BackColor = System.Drawing.Color.Transparent
        Me.Label12.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Black
        Me.Label12.Location = New System.Drawing.Point(3, 171)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(115, 23)
        Me.Label12.TabIndex = 66
        Me.Label12.Text = "Select Date"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.BackColor = System.Drawing.Color.Transparent
        Me.Label13.Font = New System.Drawing.Font("Arial", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.Black
        Me.Label13.Location = New System.Drawing.Point(7, 74)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(134, 23)
        Me.Label13.TabIndex = 65
        Me.Label13.Text = "Report Types"
        '
        'GunaButton5
        '
        Me.GunaButton5.Animated = True
        Me.GunaButton5.AnimationHoverSpeed = 1.0!
        Me.GunaButton5.AnimationSpeed = 0.05!
        Me.GunaButton5.BackColor = System.Drawing.Color.Transparent
        Me.GunaButton5.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton5.BorderColor = System.Drawing.Color.Black
        Me.GunaButton5.BorderSize = 2
        Me.GunaButton5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.GunaButton5.DialogResult = System.Windows.Forms.DialogResult.None
        Me.GunaButton5.FocusedColor = System.Drawing.Color.Empty
        Me.GunaButton5.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GunaButton5.ForeColor = System.Drawing.Color.White
        Me.GunaButton5.Image = Nothing
        Me.GunaButton5.ImageOffsetX = 40
        Me.GunaButton5.ImageSize = New System.Drawing.Size(25, 25)
        Me.GunaButton5.Location = New System.Drawing.Point(108, 286)
        Me.GunaButton5.Name = "GunaButton5"
        Me.GunaButton5.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton5.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaButton5.OnHoverForeColor = System.Drawing.Color.White
        Me.GunaButton5.OnHoverImage = Nothing
        Me.GunaButton5.OnPressedColor = System.Drawing.Color.Black
        Me.GunaButton5.Radius = 8
        Me.GunaButton5.Size = New System.Drawing.Size(210, 39)
        Me.GunaButton5.TabIndex = 64
        Me.GunaButton5.Text = "Generate Reports"
        Me.GunaButton5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.GunaButton5.TextOffsetX = 30
        '
        'Guna2ComboBox6
        '
        Me.Guna2ComboBox6.BackColor = System.Drawing.Color.Transparent
        Me.Guna2ComboBox6.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.Guna2ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Guna2ComboBox6.FocusedColor = System.Drawing.Color.Empty
        Me.Guna2ComboBox6.FocusedState.Parent = Me.Guna2ComboBox6
        Me.Guna2ComboBox6.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Guna2ComboBox6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(68, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(112, Byte), Integer))
        Me.Guna2ComboBox6.FormattingEnabled = True
        Me.Guna2ComboBox6.HoverState.Parent = Me.Guna2ComboBox6
        Me.Guna2ComboBox6.ItemHeight = 30
        Me.Guna2ComboBox6.ItemsAppearance.Parent = Me.Guna2ComboBox6
        Me.Guna2ComboBox6.Location = New System.Drawing.Point(11, 100)
        Me.Guna2ComboBox6.Name = "Guna2ComboBox6"
        Me.Guna2ComboBox6.ShadowDecoration.Parent = Me.Guna2ComboBox6
        Me.Guna2ComboBox6.Size = New System.Drawing.Size(288, 36)
        Me.Guna2ComboBox6.TabIndex = 12
        '
        'GunaLinePanel2
        '
        Me.GunaLinePanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaLinePanel2.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel2.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel2.Location = New System.Drawing.Point(20, 84)
        Me.GunaLinePanel2.Name = "GunaLinePanel2"
        Me.GunaLinePanel2.Size = New System.Drawing.Size(1040, 4)
        Me.GunaLinePanel2.TabIndex = 10
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.BackColor = System.Drawing.Color.Transparent
        Me.Label14.Font = New System.Drawing.Font("Arial", 30.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(23, 26)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(213, 46)
        Me.Label14.TabIndex = 9
        Me.Label14.Text = "REPORTS"
        '
        'PrintDocument1
        '
        '
        'PrintPreviewDialog1
        '
        Me.PrintPreviewDialog1.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintPreviewDialog1.ClientSize = New System.Drawing.Size(400, 300)
        Me.PrintPreviewDialog1.Enabled = True
        Me.PrintPreviewDialog1.Icon = CType(resources.GetObject("PrintPreviewDialog1.Icon"), System.Drawing.Icon)
        Me.PrintPreviewDialog1.Name = "PrintPreviewDialog1"
        Me.PrintPreviewDialog1.Visible = False
        '
        'FrmReports
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1369, 789)
        Me.Controls.Add(Me.Guna2GradientPanel1)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmReports"
        Me.Text = "FrmReports"
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.groupDocument.ResumeLayout(False)
        Me.Guna2GroupBox1.ResumeLayout(False)
        Me.Guna2GroupBox1.PerformLayout()
        Me.groupTableReport.ResumeLayout(False)
        CType(Me.dgvReport, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2GradientPanel1.ResumeLayout(False)
        Me.Guna2GradientPanel1.PerformLayout()
        Me.Guna2GroupBox6.ResumeLayout(False)
        Me.Guna2GroupBox6.PerformLayout()
        Me.Guna2GroupBox7.ResumeLayout(False)
        Me.Guna2GroupBox7.PerformLayout()
        Me.Guna2GroupBox8.ResumeLayout(False)
        Me.Guna2GroupBox8.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents GunaLinePanel1 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents groupTableReport As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents btnYearly As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnMonthly As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnWeekly As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnDaily As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Guna2GroupBox5 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2GroupBox6 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2DateTimePicker4 As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents GunaButton3 As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2ComboBox4 As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Guna2GroupBox7 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2DateTimePicker5 As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents GunaButton4 As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2ComboBox5 As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents Guna2GroupBox8 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents Guna2DateTimePicker6 As Guna.UI2.WinForms.Guna2DateTimePicker
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents GunaButton5 As Guna.UI.WinForms.GunaButton
    Friend WithEvents Guna2ComboBox6 As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents GunaLinePanel2 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents dgvReport As Guna.UI2.WinForms.Guna2DataGridView
    Friend WithEvents lblMessage As System.Windows.Forms.Label
    Friend WithEvents btnPrint As Guna.UI.WinForms.GunaButton
    Friend WithEvents PrintDocument1 As System.Drawing.Printing.PrintDocument
    Friend WithEvents PrintPreviewDialog1 As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents Guna2GroupBox1 As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents dtpEnd As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpStart As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents btnSelectReturnedRental As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnSelectNewRental As Guna.UI.WinForms.GunaButton
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents groupDocument As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents gunaPanel As Guna.UI.WinForms.GunaPanel
    Friend WithEvents DocumentReturned As System.Drawing.Printing.PrintDocument
    Friend WithEvents DocumentNewRental As System.Drawing.Printing.PrintDocument
End Class
