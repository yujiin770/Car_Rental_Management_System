<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        Dim ChartArea6 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend6 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series6 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel2 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.GunaSeparator2 = New Guna.UI.WinForms.GunaSeparator()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblRevenue = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.GunaSeparator1 = New Guna.UI.WinForms.GunaSeparator()
        Me.lblTotalRentals = New System.Windows.Forms.Label()
        Me.lblModel = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Guna2GradientPanel5 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.chartEmployeeRevenueRankings = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Guna2GradientPanel4 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.Guna2GradientPanel3 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblAvailableVehicles = New System.Windows.Forms.Label()
        Me.lblRentedVehicles = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Guna2GradientPanel1 = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.lblMaintenance = New System.Windows.Forms.Label()
        Me.lblTotalVehicles = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GunaLinePanel1 = New Guna.UI.WinForms.GunaLinePanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Guna2CircleButton1 = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.btnNotification = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.btnYearly = New Guna.UI.WinForms.GunaButton()
        Me.btnMonthly = New Guna.UI.WinForms.GunaButton()
        Me.btnWeekly = New Guna.UI.WinForms.GunaButton()
        Me.btnDaily = New Guna.UI.WinForms.GunaButton()
        Me.ImgVehicle = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.dgvLogs = New Guna.UI.WinForms.GunaDataGridView()
        Me.btnHideNotification = New Guna.UI2.WinForms.Guna2CircleButton()
        Me.lblStatusNotification = New System.Windows.Forms.Label()
        Me.MainPanel.SuspendLayout()
        Me.Guna2GradientPanel2.SuspendLayout()
        Me.Guna2GradientPanel5.SuspendLayout()
        CType(Me.chartEmployeeRevenueRankings, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Guna2GradientPanel4.SuspendLayout()
        Me.Guna2GradientPanel3.SuspendLayout()
        Me.Guna2GradientPanel1.SuspendLayout()
        CType(Me.ImgVehicle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvLogs, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BackColor = System.Drawing.Color.Transparent
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.Controls.Add(Me.lblStatusNotification)
        Me.MainPanel.Controls.Add(Me.btnHideNotification)
        Me.MainPanel.Controls.Add(Me.Guna2CircleButton1)
        Me.MainPanel.Controls.Add(Me.btnNotification)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel2)
        Me.MainPanel.Controls.Add(Me.Label9)
        Me.MainPanel.Controls.Add(Me.Label8)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel5)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel4)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel3)
        Me.MainPanel.Controls.Add(Me.Guna2GradientPanel1)
        Me.MainPanel.Controls.Add(Me.GunaLinePanel1)
        Me.MainPanel.Controls.Add(Me.Label1)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(286, -15)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1078, 854)
        Me.MainPanel.TabIndex = 2
        Me.MainPanel.UseTransparentBackground = True
        '
        'Guna2GradientPanel2
        '
        Me.Guna2GradientPanel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientPanel2.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel2.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel2.BorderRadius = 20
        Me.Guna2GradientPanel2.BorderThickness = 6
        Me.Guna2GradientPanel2.Controls.Add(Me.GunaSeparator2)
        Me.Guna2GradientPanel2.Controls.Add(Me.btnYearly)
        Me.Guna2GradientPanel2.Controls.Add(Me.btnMonthly)
        Me.Guna2GradientPanel2.Controls.Add(Me.btnWeekly)
        Me.Guna2GradientPanel2.Controls.Add(Me.btnDaily)
        Me.Guna2GradientPanel2.Controls.Add(Me.Label13)
        Me.Guna2GradientPanel2.Controls.Add(Me.lblRevenue)
        Me.Guna2GradientPanel2.Controls.Add(Me.Label12)
        Me.Guna2GradientPanel2.Controls.Add(Me.GunaSeparator1)
        Me.Guna2GradientPanel2.Controls.Add(Me.lblTotalRentals)
        Me.Guna2GradientPanel2.Controls.Add(Me.lblModel)
        Me.Guna2GradientPanel2.Controls.Add(Me.Label6)
        Me.Guna2GradientPanel2.Controls.Add(Me.ImgVehicle)
        Me.Guna2GradientPanel2.Controls.Add(Me.Label10)
        Me.Guna2GradientPanel2.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel2.CustomBorderThickness = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.Guna2GradientPanel2.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel2.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel2.Location = New System.Drawing.Point(371, 108)
        Me.Guna2GradientPanel2.Name = "Guna2GradientPanel2"
        Me.Guna2GradientPanel2.ShadowDecoration.Parent = Me.Guna2GradientPanel2
        Me.Guna2GradientPanel2.Size = New System.Drawing.Size(684, 296)
        Me.Guna2GradientPanel2.TabIndex = 32
        '
        'GunaSeparator2
        '
        Me.GunaSeparator2.LineColor = System.Drawing.Color.Silver
        Me.GunaSeparator2.Location = New System.Drawing.Point(22, 232)
        Me.GunaSeparator2.Name = "GunaSeparator2"
        Me.GunaSeparator2.Size = New System.Drawing.Size(647, 10)
        Me.GunaSeparator2.TabIndex = 45
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label13.ForeColor = System.Drawing.Color.Gold
        Me.Label13.Location = New System.Drawing.Point(18, 100)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(132, 23)
        Me.Label13.TabIndex = 6
        Me.Label13.Text = "Total Rentals:"
        '
        'lblRevenue
        '
        Me.lblRevenue.Font = New System.Drawing.Font("Verdana", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRevenue.ForeColor = System.Drawing.Color.White
        Me.lblRevenue.Location = New System.Drawing.Point(22, 182)
        Me.lblRevenue.Name = "lblRevenue"
        Me.lblRevenue.Size = New System.Drawing.Size(279, 47)
        Me.lblRevenue.TabIndex = 5
        Me.lblRevenue.Text = "₱ 0.00"
        Me.lblRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label12.ForeColor = System.Drawing.Color.Gold
        Me.Label12.Location = New System.Drawing.Point(18, 159)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(161, 23)
        Me.Label12.TabIndex = 4
        Me.Label12.Text = "Weekly Revenue:"
        '
        'GunaSeparator1
        '
        Me.GunaSeparator1.LineColor = System.Drawing.Color.Silver
        Me.GunaSeparator1.Location = New System.Drawing.Point(22, 34)
        Me.GunaSeparator1.Name = "GunaSeparator1"
        Me.GunaSeparator1.Size = New System.Drawing.Size(279, 10)
        Me.GunaSeparator1.TabIndex = 3
        '
        'lblTotalRentals
        '
        Me.lblTotalRentals.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalRentals.ForeColor = System.Drawing.Color.White
        Me.lblTotalRentals.Location = New System.Drawing.Point(33, 129)
        Me.lblTotalRentals.Name = "lblTotalRentals"
        Me.lblTotalRentals.Size = New System.Drawing.Size(268, 23)
        Me.lblTotalRentals.TabIndex = 2
        Me.lblTotalRentals.Text = "0"
        Me.lblTotalRentals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblModel
        '
        Me.lblModel.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblModel.ForeColor = System.Drawing.Color.White
        Me.lblModel.Location = New System.Drawing.Point(33, 70)
        Me.lblModel.Name = "lblModel"
        Me.lblModel.Size = New System.Drawing.Size(265, 30)
        Me.lblModel.TabIndex = 2
        Me.lblModel.Text = "Example Example"
        Me.lblModel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label6.ForeColor = System.Drawing.Color.Gold
        Me.Label6.Location = New System.Drawing.Point(18, 47)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(68, 23)
        Me.Label6.TabIndex = 0
        Me.Label6.Text = "Model:"
        '
        'Label10
        '
        Me.Label10.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label10.ForeColor = System.Drawing.Color.Gold
        Me.Label10.Location = New System.Drawing.Point(18, 11)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(294, 23)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "Best Vehicle of the Week"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Arial Black", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.White
        Me.Label9.Location = New System.Drawing.Point(26, 416)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(346, 27)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Recent Rented Vehicles (TOP 5)"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Arial Black", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.White
        Me.Label8.Location = New System.Drawing.Point(529, 416)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(176, 27)
        Me.Label8.TabIndex = 0
        Me.Label8.Text = "Statistic Charts"
        '
        'Guna2GradientPanel5
        '
        Me.Guna2GradientPanel5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientPanel5.AutoScroll = True
        Me.Guna2GradientPanel5.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel5.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel5.BorderRadius = 20
        Me.Guna2GradientPanel5.BorderThickness = 6
        Me.Guna2GradientPanel5.Controls.Add(Me.Label14)
        Me.Guna2GradientPanel5.Controls.Add(Me.chartEmployeeRevenueRankings)
        Me.Guna2GradientPanel5.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel5.CustomBorderThickness = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.Guna2GradientPanel5.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel5.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel5.Location = New System.Drawing.Point(543, 446)
        Me.Guna2GradientPanel5.Name = "Guna2GradientPanel5"
        Me.Guna2GradientPanel5.ShadowDecoration.Parent = Me.Guna2GradientPanel5
        Me.Guna2GradientPanel5.Size = New System.Drawing.Size(512, 346)
        Me.Guna2GradientPanel5.TabIndex = 35
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Arial Black", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.White
        Me.Label14.Location = New System.Drawing.Point(56, 16)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(317, 27)
        Me.Label14.TabIndex = 36
        Me.Label14.Text = "Employee Revenue Rankings"
        '
        'chartEmployeeRevenueRankings
        '
        ChartArea6.Name = "ChartArea1"
        Me.chartEmployeeRevenueRankings.ChartAreas.Add(ChartArea6)
        Legend6.Name = "Legend1"
        Me.chartEmployeeRevenueRankings.Legends.Add(Legend6)
        Me.chartEmployeeRevenueRankings.Location = New System.Drawing.Point(30, 55)
        Me.chartEmployeeRevenueRankings.Name = "chartEmployeeRevenueRankings"
        Series6.ChartArea = "ChartArea1"
        Series6.Legend = "Legend1"
        Series6.Name = "Series1"
        Me.chartEmployeeRevenueRankings.Series.Add(Series6)
        Me.chartEmployeeRevenueRankings.Size = New System.Drawing.Size(450, 272)
        Me.chartEmployeeRevenueRankings.TabIndex = 1
        Me.chartEmployeeRevenueRankings.Text = "chartEmployeeRevenueRankings"
        '
        'Guna2GradientPanel4
        '
        Me.Guna2GradientPanel4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientPanel4.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel4.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel4.BorderRadius = 20
        Me.Guna2GradientPanel4.BorderThickness = 6
        Me.Guna2GradientPanel4.Controls.Add(Me.dgvLogs)
        Me.Guna2GradientPanel4.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel4.CustomBorderThickness = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.Guna2GradientPanel4.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel4.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel4.Location = New System.Drawing.Point(20, 446)
        Me.Guna2GradientPanel4.Name = "Guna2GradientPanel4"
        Me.Guna2GradientPanel4.ShadowDecoration.Parent = Me.Guna2GradientPanel4
        Me.Guna2GradientPanel4.Size = New System.Drawing.Size(501, 346)
        Me.Guna2GradientPanel4.TabIndex = 34
        '
        'Guna2GradientPanel3
        '
        Me.Guna2GradientPanel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Guna2GradientPanel3.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel3.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel3.BorderRadius = 20
        Me.Guna2GradientPanel3.BorderThickness = 6
        Me.Guna2GradientPanel3.Controls.Add(Me.lblAvailableVehicles)
        Me.Guna2GradientPanel3.Controls.Add(Me.lblRentedVehicles)
        Me.Guna2GradientPanel3.Controls.Add(Me.Label7)
        Me.Guna2GradientPanel3.Controls.Add(Me.Label5)
        Me.Guna2GradientPanel3.Controls.Add(Me.PictureBox3)
        Me.Guna2GradientPanel3.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel3.CustomBorderThickness = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.Guna2GradientPanel3.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel3.Location = New System.Drawing.Point(20, 256)
        Me.Guna2GradientPanel3.Name = "Guna2GradientPanel3"
        Me.Guna2GradientPanel3.ShadowDecoration.Parent = Me.Guna2GradientPanel3
        Me.Guna2GradientPanel3.Size = New System.Drawing.Size(332, 148)
        Me.Guna2GradientPanel3.TabIndex = 33
        '
        'lblAvailableVehicles
        '
        Me.lblAvailableVehicles.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblAvailableVehicles.ForeColor = System.Drawing.Color.White
        Me.lblAvailableVehicles.Location = New System.Drawing.Point(137, 94)
        Me.lblAvailableVehicles.Name = "lblAvailableVehicles"
        Me.lblAvailableVehicles.Size = New System.Drawing.Size(170, 23)
        Me.lblAvailableVehicles.TabIndex = 2
        Me.lblAvailableVehicles.Text = "0"
        Me.lblAvailableVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblRentedVehicles
        '
        Me.lblRentedVehicles.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblRentedVehicles.ForeColor = System.Drawing.Color.White
        Me.lblRentedVehicles.Location = New System.Drawing.Point(129, 34)
        Me.lblRentedVehicles.Name = "lblRentedVehicles"
        Me.lblRentedVehicles.Size = New System.Drawing.Size(186, 29)
        Me.lblRentedVehicles.TabIndex = 2
        Me.lblRentedVehicles.Text = "0"
        Me.lblRentedVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label7.ForeColor = System.Drawing.Color.Gold
        Me.Label7.Location = New System.Drawing.Point(141, 11)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(160, 23)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Currently Rented"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label5.ForeColor = System.Drawing.Color.Gold
        Me.Label5.Location = New System.Drawing.Point(152, 71)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(136, 23)
        Me.Label5.TabIndex = 0
        Me.Label5.Text = "Available Cars"
        '
        'Guna2GradientPanel1
        '
        Me.Guna2GradientPanel1.BackColor = System.Drawing.Color.Transparent
        Me.Guna2GradientPanel1.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel1.BorderRadius = 20
        Me.Guna2GradientPanel1.BorderThickness = 6
        Me.Guna2GradientPanel1.Controls.Add(Me.lblMaintenance)
        Me.Guna2GradientPanel1.Controls.Add(Me.lblTotalVehicles)
        Me.Guna2GradientPanel1.Controls.Add(Me.PictureBox1)
        Me.Guna2GradientPanel1.Controls.Add(Me.Label16)
        Me.Guna2GradientPanel1.Controls.Add(Me.Label2)
        Me.Guna2GradientPanel1.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.Guna2GradientPanel1.CustomBorderThickness = New System.Windows.Forms.Padding(16, 0, 0, 0)
        Me.Guna2GradientPanel1.FillColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Guna2GradientPanel1.Location = New System.Drawing.Point(20, 108)
        Me.Guna2GradientPanel1.Name = "Guna2GradientPanel1"
        Me.Guna2GradientPanel1.ShadowDecoration.Parent = Me.Guna2GradientPanel1
        Me.Guna2GradientPanel1.Size = New System.Drawing.Size(332, 137)
        Me.Guna2GradientPanel1.TabIndex = 31
        '
        'lblMaintenance
        '
        Me.lblMaintenance.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblMaintenance.ForeColor = System.Drawing.Color.White
        Me.lblMaintenance.Location = New System.Drawing.Point(129, 93)
        Me.lblMaintenance.Name = "lblMaintenance"
        Me.lblMaintenance.Size = New System.Drawing.Size(186, 29)
        Me.lblMaintenance.TabIndex = 4
        Me.lblMaintenance.Text = "0"
        Me.lblMaintenance.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblTotalVehicles
        '
        Me.lblTotalVehicles.Font = New System.Drawing.Font("Verdana", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalVehicles.ForeColor = System.Drawing.Color.White
        Me.lblTotalVehicles.Location = New System.Drawing.Point(135, 34)
        Me.lblTotalVehicles.Name = "lblTotalVehicles"
        Me.lblTotalVehicles.Size = New System.Drawing.Size(171, 30)
        Me.lblTotalVehicles.TabIndex = 2
        Me.lblTotalVehicles.Text = "0"
        Me.lblTotalVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label16.ForeColor = System.Drawing.Color.Gold
        Me.Label16.Location = New System.Drawing.Point(141, 70)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(175, 23)
        Me.Label16.TabIndex = 3
        Me.Label16.Text = "Total Maintenance"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial Black", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label2.ForeColor = System.Drawing.Color.Gold
        Me.Label2.Location = New System.Drawing.Point(152, 11)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(135, 23)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "Total Vehicles"
        '
        'GunaLinePanel1
        '
        Me.GunaLinePanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.GunaLinePanel1.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel1.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel1.Location = New System.Drawing.Point(20, 93)
        Me.GunaLinePanel1.Name = "GunaLinePanel1"
        Me.GunaLinePanel1.Size = New System.Drawing.Size(1040, 4)
        Me.GunaLinePanel1.TabIndex = 10
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Font = New System.Drawing.Font("Arial", 30.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(23, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(281, 46)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "DASHBOARD"
        '
        'Guna2CircleButton1
        '
        Me.Guna2CircleButton1.CheckedState.Parent = Me.Guna2CircleButton1
        Me.Guna2CircleButton1.CustomImages.Parent = Me.Guna2CircleButton1
        Me.Guna2CircleButton1.FillColor = System.Drawing.Color.Gray
        Me.Guna2CircleButton1.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Guna2CircleButton1.ForeColor = System.Drawing.Color.White
        Me.Guna2CircleButton1.HoverState.Parent = Me.Guna2CircleButton1
        Me.Guna2CircleButton1.Image = Global.WindowsApplication1.My.Resources.Resources.Notification
        Me.Guna2CircleButton1.ImageSize = New System.Drawing.Size(30, 30)
        Me.Guna2CircleButton1.Location = New System.Drawing.Point(3, 20)
        Me.Guna2CircleButton1.Name = "Guna2CircleButton1"
        Me.Guna2CircleButton1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.Guna2CircleButton1.ShadowDecoration.Parent = Me.Guna2CircleButton1
        Me.Guna2CircleButton1.Size = New System.Drawing.Size(29, 12)
        Me.Guna2CircleButton1.TabIndex = 47
        Me.Guna2CircleButton1.UseTransparentBackground = True
        '
        'btnNotification
        '
        Me.btnNotification.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnNotification.Animated = True
        Me.btnNotification.BorderColor = System.Drawing.Color.Transparent
        Me.btnNotification.BorderThickness = 3
        Me.btnNotification.CheckedState.Parent = Me.btnNotification
        Me.btnNotification.CustomImages.Parent = Me.btnNotification
        Me.btnNotification.FillColor = System.Drawing.Color.Gray
        Me.btnNotification.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnNotification.ForeColor = System.Drawing.Color.White
        Me.btnNotification.HoverState.BorderColor = System.Drawing.Color.Lime
        Me.btnNotification.HoverState.FillColor = System.Drawing.Color.DimGray
        Me.btnNotification.HoverState.Image = Global.WindowsApplication1.My.Resources.Resources.Block_Notification
        Me.btnNotification.HoverState.Parent = Me.btnNotification
        Me.btnNotification.Image = Global.WindowsApplication1.My.Resources.Resources.Notification
        Me.btnNotification.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnNotification.Location = New System.Drawing.Point(1010, 29)
        Me.btnNotification.Name = "btnNotification"
        Me.btnNotification.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.btnNotification.ShadowDecoration.Parent = Me.btnNotification
        Me.btnNotification.Size = New System.Drawing.Size(50, 50)
        Me.btnNotification.TabIndex = 36
        Me.btnNotification.UseTransparentBackground = True
        '
        'btnYearly
        '
        Me.btnYearly.Animated = True
        Me.btnYearly.AnimationHoverSpeed = 1.0!
        Me.btnYearly.AnimationSpeed = 0.05!
        Me.btnYearly.BackColor = System.Drawing.Color.Transparent
        Me.btnYearly.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnYearly.BorderColor = System.Drawing.Color.Black
        Me.btnYearly.BorderSize = 2
        Me.btnYearly.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnYearly.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnYearly.FocusedColor = System.Drawing.Color.Empty
        Me.btnYearly.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnYearly.ForeColor = System.Drawing.SystemColors.Window
        Me.btnYearly.Image = Nothing
        Me.btnYearly.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnYearly.ImageOffsetX = 45
        Me.btnYearly.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnYearly.Location = New System.Drawing.Point(547, 245)
        Me.btnYearly.Name = "btnYearly"
        Me.btnYearly.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnYearly.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnYearly.OnHoverForeColor = System.Drawing.Color.White
        Me.btnYearly.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.right_arrow_animated
        Me.btnYearly.OnPressedColor = System.Drawing.Color.Black
        Me.btnYearly.Radius = 8
        Me.btnYearly.Size = New System.Drawing.Size(122, 39)
        Me.btnYearly.TabIndex = 44
        Me.btnYearly.Text = "Yearly"
        Me.btnYearly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnYearly.UseTransfarantBackground = True
        '
        'btnMonthly
        '
        Me.btnMonthly.Animated = True
        Me.btnMonthly.AnimationHoverSpeed = 1.0!
        Me.btnMonthly.AnimationSpeed = 0.05!
        Me.btnMonthly.BackColor = System.Drawing.Color.Transparent
        Me.btnMonthly.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnMonthly.BorderColor = System.Drawing.Color.Black
        Me.btnMonthly.BorderSize = 2
        Me.btnMonthly.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMonthly.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnMonthly.FocusedColor = System.Drawing.Color.Empty
        Me.btnMonthly.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMonthly.ForeColor = System.Drawing.SystemColors.Window
        Me.btnMonthly.Image = Nothing
        Me.btnMonthly.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnMonthly.ImageOffsetX = 45
        Me.btnMonthly.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnMonthly.Location = New System.Drawing.Point(372, 245)
        Me.btnMonthly.Name = "btnMonthly"
        Me.btnMonthly.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnMonthly.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnMonthly.OnHoverForeColor = System.Drawing.Color.White
        Me.btnMonthly.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.right_arrow_animated
        Me.btnMonthly.OnPressedColor = System.Drawing.Color.Black
        Me.btnMonthly.Radius = 8
        Me.btnMonthly.Size = New System.Drawing.Size(122, 39)
        Me.btnMonthly.TabIndex = 44
        Me.btnMonthly.Text = "Monthly"
        Me.btnMonthly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnMonthly.UseTransfarantBackground = True
        '
        'btnWeekly
        '
        Me.btnWeekly.Animated = True
        Me.btnWeekly.AnimationHoverSpeed = 1.0!
        Me.btnWeekly.AnimationSpeed = 0.05!
        Me.btnWeekly.BackColor = System.Drawing.Color.Transparent
        Me.btnWeekly.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnWeekly.BorderColor = System.Drawing.Color.Black
        Me.btnWeekly.BorderSize = 2
        Me.btnWeekly.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnWeekly.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnWeekly.FocusedColor = System.Drawing.Color.Empty
        Me.btnWeekly.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWeekly.ForeColor = System.Drawing.SystemColors.Window
        Me.btnWeekly.Image = Nothing
        Me.btnWeekly.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnWeekly.ImageOffsetX = 45
        Me.btnWeekly.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnWeekly.Location = New System.Drawing.Point(202, 245)
        Me.btnWeekly.Name = "btnWeekly"
        Me.btnWeekly.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnWeekly.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnWeekly.OnHoverForeColor = System.Drawing.Color.White
        Me.btnWeekly.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.right_arrow_animated
        Me.btnWeekly.OnPressedColor = System.Drawing.Color.Black
        Me.btnWeekly.Radius = 8
        Me.btnWeekly.Size = New System.Drawing.Size(122, 39)
        Me.btnWeekly.TabIndex = 44
        Me.btnWeekly.Text = "Weekly"
        Me.btnWeekly.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnWeekly.UseTransfarantBackground = True
        '
        'btnDaily
        '
        Me.btnDaily.Animated = True
        Me.btnDaily.AnimationHoverSpeed = 1.0!
        Me.btnDaily.AnimationSpeed = 0.05!
        Me.btnDaily.BackColor = System.Drawing.Color.Transparent
        Me.btnDaily.BaseColor = System.Drawing.Color.FromArgb(CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnDaily.BorderColor = System.Drawing.Color.Black
        Me.btnDaily.BorderSize = 2
        Me.btnDaily.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDaily.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnDaily.FocusedColor = System.Drawing.Color.Empty
        Me.btnDaily.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDaily.ForeColor = System.Drawing.SystemColors.Window
        Me.btnDaily.Image = Nothing
        Me.btnDaily.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnDaily.ImageOffsetX = 45
        Me.btnDaily.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnDaily.Location = New System.Drawing.Point(22, 245)
        Me.btnDaily.Name = "btnDaily"
        Me.btnDaily.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnDaily.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnDaily.OnHoverForeColor = System.Drawing.Color.White
        Me.btnDaily.OnHoverImage = Global.WindowsApplication1.My.Resources.Resources.right_arrow_animated
        Me.btnDaily.OnPressedColor = System.Drawing.Color.Black
        Me.btnDaily.Radius = 8
        Me.btnDaily.Size = New System.Drawing.Size(122, 39)
        Me.btnDaily.TabIndex = 44
        Me.btnDaily.Text = "Daily"
        Me.btnDaily.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnDaily.UseTransfarantBackground = True
        '
        'ImgVehicle
        '
        Me.ImgVehicle.Image = Global.WindowsApplication1.My.Resources.Resources.background_image
        Me.ImgVehicle.Location = New System.Drawing.Point(307, 11)
        Me.ImgVehicle.Name = "ImgVehicle"
        Me.ImgVehicle.Size = New System.Drawing.Size(362, 218)
        Me.ImgVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.ImgVehicle.TabIndex = 1
        Me.ImgVehicle.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.WindowsApplication1.My.Resources.Resources.car_rent
        Me.PictureBox3.Location = New System.Drawing.Point(23, 34)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(102, 88)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox3.TabIndex = 1
        Me.PictureBox3.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.WindowsApplication1.My.Resources.Resources.car
        Me.PictureBox1.Location = New System.Drawing.Point(23, 18)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(102, 105)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'dgvLogs
        '
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(201, Byte), Integer), CType(CType(197, Byte), Integer))
        Me.dgvLogs.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle16
        Me.dgvLogs.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvLogs.BackgroundColor = System.Drawing.Color.White
        Me.dgvLogs.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvLogs.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLogs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvLogs.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle17
        Me.dgvLogs.ColumnHeadersHeight = 20
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(216, Byte), Integer))
        DataGridViewCellStyle18.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle18.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(125, Byte), Integer))
        DataGridViewCellStyle18.SelectionForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvLogs.DefaultCellStyle = DataGridViewCellStyle18
        Me.dgvLogs.EnableHeadersVisualStyles = False
        Me.dgvLogs.GridColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(188, Byte), Integer))
        Me.dgvLogs.Location = New System.Drawing.Point(23, 16)
        Me.dgvLogs.Name = "dgvLogs"
        Me.dgvLogs.ReadOnly = True
        Me.dgvLogs.RowHeadersVisible = False
        Me.dgvLogs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvLogs.Size = New System.Drawing.Size(460, 311)
        Me.dgvLogs.TabIndex = 1
        Me.dgvLogs.Theme = Guna.UI.WinForms.GunaDataGridViewPresetThemes.Alizarin
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(201, Byte), Integer), CType(CType(197, Byte), Integer))
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.Font = Nothing
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty
        Me.dgvLogs.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty
        Me.dgvLogs.ThemeStyle.BackColor = System.Drawing.Color.White
        Me.dgvLogs.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(188, Byte), Integer))
        Me.dgvLogs.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(76, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.dgvLogs.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        Me.dgvLogs.ThemeStyle.HeaderStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dgvLogs.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White
        Me.dgvLogs.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing
        Me.dgvLogs.ThemeStyle.HeaderStyle.Height = 20
        Me.dgvLogs.ThemeStyle.ReadOnly = True
        Me.dgvLogs.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.FromArgb(CType(CType(249, Byte), Integer), CType(CType(219, Byte), Integer), CType(CType(216, Byte), Integer))
        Me.dgvLogs.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvLogs.ThemeStyle.RowsStyle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dgvLogs.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.Black
        Me.dgvLogs.ThemeStyle.RowsStyle.Height = 22
        Me.dgvLogs.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(239, Byte), Integer), CType(CType(135, Byte), Integer), CType(CType(125, Byte), Integer))
        Me.dgvLogs.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.Black
        '
        'btnHideNotification
        '
        Me.btnHideNotification.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnHideNotification.Animated = True
        Me.btnHideNotification.CheckedState.Parent = Me.btnHideNotification
        Me.btnHideNotification.CustomImages.Parent = Me.btnHideNotification
        Me.btnHideNotification.FillColor = System.Drawing.Color.Gray
        Me.btnHideNotification.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnHideNotification.ForeColor = System.Drawing.Color.White
        Me.btnHideNotification.HoverState.Image = Global.WindowsApplication1.My.Resources.Resources.Block_Notification
        Me.btnHideNotification.HoverState.Parent = Me.btnHideNotification
        Me.btnHideNotification.Image = Global.WindowsApplication1.My.Resources.Resources.x_close
        Me.btnHideNotification.ImageSize = New System.Drawing.Size(30, 30)
        Me.btnHideNotification.Location = New System.Drawing.Point(848, 29)
        Me.btnHideNotification.Name = "btnHideNotification"
        Me.btnHideNotification.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle
        Me.btnHideNotification.ShadowDecoration.Parent = Me.btnHideNotification
        Me.btnHideNotification.Size = New System.Drawing.Size(50, 50)
        Me.btnHideNotification.TabIndex = 48
        Me.btnHideNotification.UseTransparentBackground = True
        '
        'lblStatusNotification
        '
        Me.lblStatusNotification.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatusNotification.ForeColor = System.Drawing.Color.Lime
        Me.lblStatusNotification.Location = New System.Drawing.Point(904, 29)
        Me.lblStatusNotification.Name = "lblStatusNotification"
        Me.lblStatusNotification.Size = New System.Drawing.Size(100, 50)
        Me.lblStatusNotification.TabIndex = 46
        Me.lblStatusNotification.Text = "Status:" & Global.Microsoft.VisualBasic.ChrW(10) & "Shown"
        Me.lblStatusNotification.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'frmDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(1369, 789)
        Me.Controls.Add(Me.MainPanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "frmDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmDashboard"
        Me.MainPanel.ResumeLayout(False)
        Me.MainPanel.PerformLayout()
        Me.Guna2GradientPanel2.ResumeLayout(False)
        Me.Guna2GradientPanel2.PerformLayout()
        Me.Guna2GradientPanel5.ResumeLayout(False)
        Me.Guna2GradientPanel5.PerformLayout()
        CType(Me.chartEmployeeRevenueRankings, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Guna2GradientPanel4.ResumeLayout(False)
        Me.Guna2GradientPanel3.ResumeLayout(False)
        Me.Guna2GradientPanel3.PerformLayout()
        Me.Guna2GradientPanel1.ResumeLayout(False)
        Me.Guna2GradientPanel1.PerformLayout()
        CType(Me.ImgVehicle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvLogs, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents GunaLinePanel1 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Guna2GradientPanel1 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents lblTotalVehicles As System.Windows.Forms.Label
    Friend WithEvents Guna2GradientPanel3 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents lblRentedVehicles As System.Windows.Forms.Label
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents lblAvailableVehicles As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Guna2GradientPanel4 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Guna2GradientPanel5 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents chartEmployeeRevenueRankings As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Guna2GradientPanel2 As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents lblRevenue As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents GunaSeparator1 As Guna.UI.WinForms.GunaSeparator
    Friend WithEvents lblTotalRentals As System.Windows.Forms.Label
    Friend WithEvents lblModel As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents ImgVehicle As System.Windows.Forms.PictureBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents GunaSeparator2 As Guna.UI.WinForms.GunaSeparator
    Friend WithEvents btnYearly As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnMonthly As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnWeekly As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnDaily As Guna.UI.WinForms.GunaButton
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents lblMaintenance As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents btnNotification As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents Guna2CircleButton1 As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents dgvLogs As Guna.UI.WinForms.GunaDataGridView
    Friend WithEvents btnHideNotification As Guna.UI2.WinForms.Guna2CircleButton
    Friend WithEvents lblStatusNotification As System.Windows.Forms.Label
End Class
