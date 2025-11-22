<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmNewRental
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
        Dim Animation1 As Guna.UI2.AnimatorNS.Animation = New Guna.UI2.AnimatorNS.Animation()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmNewRental))
        Me.MainPanel = New Guna.UI2.WinForms.Guna2GradientPanel()
        Me.groupConfirm = New Guna.UI2.WinForms.Guna2GroupBox()
        Me.btnShowReceipt = New Guna.UI.WinForms.GunaButton()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtDownpayment = New Guna.UI.WinForms.GunaTextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblDownpayment = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtpEndDate = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.dtpStartDate = New Guna.UI.WinForms.GunaDateTimePicker()
        Me.lblCost = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.lblTotalCost = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbPayment = New Guna.UI2.WinForms.Guna2ComboBox()
        Me.btnCheckout = New Guna.UI.WinForms.GunaButton()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.lblRentalDuration = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.btnContinue = New Guna.UI.WinForms.GunaButton()
        Me.GunaLinePanel1 = New Guna.UI.WinForms.GunaLinePanel()
        Me.GunaLabel1 = New Guna.UI.WinForms.GunaLabel()
        Me.btnClear = New Guna.UI.WinForms.GunaButton()
        Me.timerHide = New System.Windows.Forms.Timer(Me.components)
        Me.timerSuccess = New System.Windows.Forms.Timer(Me.components)
        Me.transitionSlide = New Guna.UI2.WinForms.Guna2Transition()
        Me.PrintReceiptPreviewDialog = New System.Windows.Forms.PrintPreviewDialog()
        Me.PrintReceiptDocument = New System.Drawing.Printing.PrintDocument()
        Me.MainPanel.SuspendLayout()
        Me.groupConfirm.SuspendLayout()
        Me.SuspendLayout()
        '
        'MainPanel
        '
        Me.MainPanel.BorderColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.MainPanel.BorderRadius = 20
        Me.MainPanel.Controls.Add(Me.groupConfirm)
        Me.MainPanel.Controls.Add(Me.btnContinue)
        Me.transitionSlide.SetDecoration(Me.MainPanel, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.MainPanel.FillColor = System.Drawing.Color.FromArgb(CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.MainPanel.FillColor2 = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.MainPanel.Location = New System.Drawing.Point(286, 107)
        Me.MainPanel.Name = "MainPanel"
        Me.MainPanel.ShadowDecoration.Parent = Me.MainPanel
        Me.MainPanel.Size = New System.Drawing.Size(1086, 732)
        Me.MainPanel.TabIndex = 2
        '
        'groupConfirm
        '
        Me.groupConfirm.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.groupConfirm.BackColor = System.Drawing.Color.Transparent
        Me.groupConfirm.BorderColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.groupConfirm.BorderRadius = 20
        Me.groupConfirm.BorderThickness = 0
        Me.groupConfirm.Controls.Add(Me.btnShowReceipt)
        Me.groupConfirm.Controls.Add(Me.Label5)
        Me.groupConfirm.Controls.Add(Me.txtDownpayment)
        Me.groupConfirm.Controls.Add(Me.Label3)
        Me.groupConfirm.Controls.Add(Me.lblDownpayment)
        Me.groupConfirm.Controls.Add(Me.Label4)
        Me.groupConfirm.Controls.Add(Me.Label2)
        Me.groupConfirm.Controls.Add(Me.dtpEndDate)
        Me.groupConfirm.Controls.Add(Me.dtpStartDate)
        Me.groupConfirm.Controls.Add(Me.lblCost)
        Me.groupConfirm.Controls.Add(Me.Label17)
        Me.groupConfirm.Controls.Add(Me.lblTotalCost)
        Me.groupConfirm.Controls.Add(Me.Label1)
        Me.groupConfirm.Controls.Add(Me.cmbPayment)
        Me.groupConfirm.Controls.Add(Me.btnCheckout)
        Me.groupConfirm.Controls.Add(Me.Label26)
        Me.groupConfirm.Controls.Add(Me.Label19)
        Me.groupConfirm.Controls.Add(Me.lblRentalDuration)
        Me.groupConfirm.Controls.Add(Me.Label23)
        Me.groupConfirm.Controls.Add(Me.Label18)
        Me.groupConfirm.CustomBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.transitionSlide.SetDecoration(Me.groupConfirm, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.groupConfirm.Enabled = False
        Me.groupConfirm.FillColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.groupConfirm.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.groupConfirm.ForeColor = System.Drawing.Color.White
        Me.groupConfirm.Location = New System.Drawing.Point(23, 393)
        Me.groupConfirm.Name = "groupConfirm"
        Me.groupConfirm.ShadowDecoration.Parent = Me.groupConfirm
        Me.groupConfirm.Size = New System.Drawing.Size(1030, 461)
        Me.groupConfirm.TabIndex = 37
        Me.groupConfirm.Text = "Rental Details Confirmation"
        Me.groupConfirm.Visible = False
        '
        'btnShowReceipt
        '
        Me.btnShowReceipt.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnShowReceipt.Animated = True
        Me.btnShowReceipt.AnimationHoverSpeed = 1.0!
        Me.btnShowReceipt.AnimationSpeed = 0.05!
        Me.btnShowReceipt.BackColor = System.Drawing.Color.Transparent
        Me.btnShowReceipt.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowReceipt.BorderColor = System.Drawing.Color.Black
        Me.btnShowReceipt.BorderSize = 2
        Me.btnShowReceipt.Cursor = System.Windows.Forms.Cursors.Hand
        Me.transitionSlide.SetDecoration(Me.btnShowReceipt, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnShowReceipt.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnShowReceipt.FocusedColor = System.Drawing.Color.Empty
        Me.btnShowReceipt.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnShowReceipt.ForeColor = System.Drawing.Color.White
        Me.btnShowReceipt.Image = Nothing
        Me.btnShowReceipt.ImageOffsetX = 40
        Me.btnShowReceipt.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnShowReceipt.Location = New System.Drawing.Point(632, 222)
        Me.btnShowReceipt.Name = "btnShowReceipt"
        Me.btnShowReceipt.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowReceipt.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnShowReceipt.OnHoverForeColor = System.Drawing.Color.White
        Me.btnShowReceipt.OnHoverImage = Nothing
        Me.btnShowReceipt.OnPressedColor = System.Drawing.Color.Black
        Me.btnShowReceipt.Radius = 8
        Me.btnShowReceipt.Size = New System.Drawing.Size(138, 39)
        Me.btnShowReceipt.TabIndex = 1013
        Me.btnShowReceipt.Text = "Show Receipt"
        Me.btnShowReceipt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnShowReceipt.TextOffsetX = 30
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label5, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label5.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(284, 221)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(72, 31)
        Me.Label5.TabIndex = 1012
        Me.Label5.Text = "Day/s"
        '
        'txtDownpayment
        '
        Me.txtDownpayment.BackColor = System.Drawing.Color.Transparent
        Me.txtDownpayment.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.txtDownpayment.BorderColor = System.Drawing.Color.Silver
        Me.txtDownpayment.BorderSize = 0
        Me.txtDownpayment.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.transitionSlide.SetDecoration(Me.txtDownpayment, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.txtDownpayment.FocusedBaseColor = System.Drawing.Color.White
        Me.txtDownpayment.FocusedBorderColor = System.Drawing.Color.FromArgb(CType(CType(100, Byte), Integer), CType(CType(88, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.txtDownpayment.FocusedForeColor = System.Drawing.SystemColors.ControlText
        Me.txtDownpayment.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.txtDownpayment.ForeColor = System.Drawing.Color.White
        Me.txtDownpayment.Location = New System.Drawing.Point(245, 166)
        Me.txtDownpayment.MaxLength = 10
        Me.txtDownpayment.Name = "txtDownpayment"
        Me.txtDownpayment.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.txtDownpayment.SelectedText = ""
        Me.txtDownpayment.Size = New System.Drawing.Size(295, 36)
        Me.txtDownpayment.TabIndex = 1011
        Me.txtDownpayment.TextOffsetX = 10
        '
        'Label3
        '
        Me.Label3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label3, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(682, 264)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(304, 16)
        Me.Label3.TabIndex = 1010
        Me.Label3.Text = "Note: This is not editable unless record is removed."
        '
        'lblDownpayment
        '
        Me.lblDownpayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblDownpayment.AutoSize = True
        Me.lblDownpayment.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.lblDownpayment, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.lblDownpayment.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDownpayment.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.lblDownpayment.Location = New System.Drawing.Point(821, 143)
        Me.lblDownpayment.Name = "lblDownpayment"
        Me.lblDownpayment.Size = New System.Drawing.Size(81, 31)
        Me.lblDownpayment.TabIndex = 1009
        Me.lblDownpayment.Text = "₱ 0.00"
        '
        'Label4
        '
        Me.Label4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label4, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label4.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(644, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(180, 31)
        Me.Label4.TabIndex = 1008
        Me.Label4.Text = "Down Payment:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label2, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label2.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(63, 171)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(179, 31)
        Me.Label2.TabIndex = 1007
        Me.Label2.Text = "Down payment:"
        '
        'dtpEndDate
        '
        Me.dtpEndDate.BackColor = System.Drawing.Color.Transparent
        Me.dtpEndDate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.dtpEndDate.BorderColor = System.Drawing.Color.Black
        Me.dtpEndDate.BorderSize = 0
        Me.dtpEndDate.CustomFormat = Nothing
        Me.transitionSlide.SetDecoration(Me.dtpEndDate, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.dtpEndDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpEndDate.FocusedColor = System.Drawing.Color.White
        Me.dtpEndDate.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dtpEndDate.ForeColor = System.Drawing.Color.White
        Me.dtpEndDate.Location = New System.Drawing.Point(248, 116)
        Me.dtpEndDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpEndDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpEndDate.Name = "dtpEndDate"
        Me.dtpEndDate.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dtpEndDate.OnHoverBorderColor = System.Drawing.Color.White
        Me.dtpEndDate.OnHoverForeColor = System.Drawing.Color.White
        Me.dtpEndDate.OnPressedColor = System.Drawing.Color.Black
        Me.dtpEndDate.Size = New System.Drawing.Size(292, 34)
        Me.dtpEndDate.TabIndex = 1005
        Me.dtpEndDate.Text = "Wednesday, October 1, 2025"
        Me.dtpEndDate.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'dtpStartDate
        '
        Me.dtpStartDate.BackColor = System.Drawing.Color.Transparent
        Me.dtpStartDate.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.dtpStartDate.BorderColor = System.Drawing.Color.Black
        Me.dtpStartDate.BorderSize = 0
        Me.dtpStartDate.CustomFormat = Nothing
        Me.transitionSlide.SetDecoration(Me.dtpStartDate, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.dtpStartDate.DropDownAlign = System.Windows.Forms.LeftRightAlignment.Right
        Me.dtpStartDate.Enabled = False
        Me.dtpStartDate.FocusedColor = System.Drawing.Color.White
        Me.dtpStartDate.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold)
        Me.dtpStartDate.ForeColor = System.Drawing.Color.White
        Me.dtpStartDate.Location = New System.Drawing.Point(248, 63)
        Me.dtpStartDate.MaxDate = New Date(9998, 12, 31, 0, 0, 0, 0)
        Me.dtpStartDate.MinDate = New Date(1753, 1, 1, 0, 0, 0, 0)
        Me.dtpStartDate.Name = "dtpStartDate"
        Me.dtpStartDate.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.dtpStartDate.OnHoverBorderColor = System.Drawing.Color.White
        Me.dtpStartDate.OnHoverForeColor = System.Drawing.Color.White
        Me.dtpStartDate.OnPressedColor = System.Drawing.Color.Black
        Me.dtpStartDate.Size = New System.Drawing.Size(292, 34)
        Me.dtpStartDate.TabIndex = 1004
        Me.dtpStartDate.Text = "Wednesday, October 1, 2025"
        Me.dtpStartDate.Value = New Date(2025, 10, 1, 1, 44, 5, 276)
        '
        'lblCost
        '
        Me.lblCost.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCost.AutoSize = True
        Me.lblCost.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.lblCost, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.lblCost.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCost.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.lblCost.Location = New System.Drawing.Point(821, 102)
        Me.lblCost.Name = "lblCost"
        Me.lblCost.Size = New System.Drawing.Size(81, 31)
        Me.lblCost.TabIndex = 72
        Me.lblCost.Text = "₱ 0.00"
        '
        'Label17
        '
        Me.Label17.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label17.AutoSize = True
        Me.Label17.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label17, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label17.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(668, 102)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(156, 31)
        Me.Label17.TabIndex = 71
        Me.Label17.Text = "Rate Per Day:"
        '
        'lblTotalCost
        '
        Me.lblTotalCost.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblTotalCost.AutoSize = True
        Me.lblTotalCost.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.lblTotalCost, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.lblTotalCost.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTotalCost.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.lblTotalCost.Location = New System.Drawing.Point(821, 182)
        Me.lblTotalCost.Name = "lblTotalCost"
        Me.lblTotalCost.Size = New System.Drawing.Size(81, 31)
        Me.lblTotalCost.TabIndex = 70
        Me.lblTotalCost.Text = "₱ 0.00"
        '
        'Label1
        '
        Me.Label1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label1.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(695, 184)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(129, 31)
        Me.Label1.TabIndex = 69
        Me.Label1.Text = "Total Cost:"
        '
        'cmbPayment
        '
        Me.cmbPayment.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbPayment.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.cmbPayment, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.cmbPayment.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed
        Me.cmbPayment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbPayment.FillColor = System.Drawing.Color.DarkRed
        Me.cmbPayment.FocusedColor = System.Drawing.Color.Empty
        Me.cmbPayment.FocusedState.Parent = Me.cmbPayment
        Me.cmbPayment.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbPayment.ForeColor = System.Drawing.Color.White
        Me.cmbPayment.FormattingEnabled = True
        Me.cmbPayment.HoverState.Parent = Me.cmbPayment
        Me.cmbPayment.ItemHeight = 30
        Me.cmbPayment.Items.AddRange(New Object() {"Cash", "E-Wallet", "Debit/Credit Cards"})
        Me.cmbPayment.ItemsAppearance.Parent = Me.cmbPayment
        Me.cmbPayment.Location = New System.Drawing.Point(830, 58)
        Me.cmbPayment.Name = "cmbPayment"
        Me.cmbPayment.ShadowDecoration.Parent = Me.cmbPayment
        Me.cmbPayment.Size = New System.Drawing.Size(156, 36)
        Me.cmbPayment.TabIndex = 67
        '
        'btnCheckout
        '
        Me.btnCheckout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCheckout.Animated = True
        Me.btnCheckout.AnimationHoverSpeed = 1.0!
        Me.btnCheckout.AnimationSpeed = 0.05!
        Me.btnCheckout.BackColor = System.Drawing.Color.Transparent
        Me.btnCheckout.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnCheckout.BorderColor = System.Drawing.Color.Black
        Me.btnCheckout.BorderSize = 2
        Me.btnCheckout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.transitionSlide.SetDecoration(Me.btnCheckout, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnCheckout.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnCheckout.FocusedColor = System.Drawing.Color.Empty
        Me.btnCheckout.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnCheckout.ForeColor = System.Drawing.Color.White
        Me.btnCheckout.Image = Nothing
        Me.btnCheckout.ImageOffsetX = 40
        Me.btnCheckout.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnCheckout.Location = New System.Drawing.Point(776, 221)
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnCheckout.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnCheckout.OnHoverForeColor = System.Drawing.Color.White
        Me.btnCheckout.OnHoverImage = Nothing
        Me.btnCheckout.OnPressedColor = System.Drawing.Color.Black
        Me.btnCheckout.Radius = 8
        Me.btnCheckout.Size = New System.Drawing.Size(210, 39)
        Me.btnCheckout.TabIndex = 64
        Me.btnCheckout.Text = "Confirm and Checkout Vehicle"
        Me.btnCheckout.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnCheckout.TextOffsetX = 30
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label26, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label26.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label26.Location = New System.Drawing.Point(52, 116)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(190, 31)
        Me.Label26.TabIndex = 63
        Me.Label26.Text = "Rental End Date:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label19, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label19.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label19.Location = New System.Drawing.Point(56, 221)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(186, 31)
        Me.Label19.TabIndex = 61
        Me.Label19.Text = "Rental Duration:"
        '
        'lblRentalDuration
        '
        Me.lblRentalDuration.AutoSize = True
        Me.lblRentalDuration.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.lblRentalDuration, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.lblRentalDuration.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRentalDuration.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.lblRentalDuration.Location = New System.Drawing.Point(239, 221)
        Me.lblRentalDuration.Name = "lblRentalDuration"
        Me.lblRentalDuration.Size = New System.Drawing.Size(26, 31)
        Me.lblRentalDuration.TabIndex = 62
        Me.lblRentalDuration.Text = "0"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label23, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label23.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label23.Location = New System.Drawing.Point(45, 66)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(197, 31)
        Me.Label23.TabIndex = 58
        Me.Label23.Text = "Rental Start Date:"
        '
        'Label18
        '
        Me.Label18.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label18.AutoSize = True
        Me.Label18.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.Label18, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.Label18.Font = New System.Drawing.Font("Arial Narrow", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(626, 63)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(198, 31)
        Me.Label18.TabIndex = 52
        Me.Label18.Text = "Payment Method:"
        '
        'btnContinue
        '
        Me.btnContinue.Animated = True
        Me.btnContinue.AnimationHoverSpeed = 1.0!
        Me.btnContinue.AnimationSpeed = 0.05!
        Me.btnContinue.BackColor = System.Drawing.Color.Transparent
        Me.btnContinue.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnContinue.BorderColor = System.Drawing.Color.Black
        Me.btnContinue.BorderSize = 2
        Me.btnContinue.Cursor = System.Windows.Forms.Cursors.Hand
        Me.transitionSlide.SetDecoration(Me.btnContinue, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnContinue.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnContinue.FocusedColor = System.Drawing.Color.Empty
        Me.btnContinue.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnContinue.ForeColor = System.Drawing.Color.White
        Me.btnContinue.Image = Nothing
        Me.btnContinue.ImageOffsetX = 40
        Me.btnContinue.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnContinue.Location = New System.Drawing.Point(457, 396)
        Me.btnContinue.Name = "btnContinue"
        Me.btnContinue.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnContinue.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnContinue.OnHoverForeColor = System.Drawing.Color.White
        Me.btnContinue.OnHoverImage = Nothing
        Me.btnContinue.OnPressedColor = System.Drawing.Color.Black
        Me.btnContinue.Radius = 8
        Me.btnContinue.Size = New System.Drawing.Size(210, 39)
        Me.btnContinue.TabIndex = 73
        Me.btnContinue.Text = "Continue"
        Me.btnContinue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnContinue.TextOffsetX = 30
        '
        'GunaLinePanel1
        '
        Me.GunaLinePanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
                    Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.GunaLinePanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(240, Byte), Integer))
        Me.transitionSlide.SetDecoration(Me.GunaLinePanel1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.GunaLinePanel1.LineColor = System.Drawing.Color.Black
        Me.GunaLinePanel1.LineStyle = System.Windows.Forms.BorderStyle.None
        Me.GunaLinePanel1.Location = New System.Drawing.Point(309, 85)
        Me.GunaLinePanel1.Name = "GunaLinePanel1"
        Me.GunaLinePanel1.Size = New System.Drawing.Size(1040, 4)
        Me.GunaLinePanel1.TabIndex = 10
        '
        'GunaLabel1
        '
        Me.GunaLabel1.AutoSize = True
        Me.GunaLabel1.BackColor = System.Drawing.Color.Transparent
        Me.transitionSlide.SetDecoration(Me.GunaLabel1, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.GunaLabel1.Font = New System.Drawing.Font("Arial", 30.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle))
        Me.GunaLabel1.ForeColor = System.Drawing.Color.White
        Me.GunaLabel1.Location = New System.Drawing.Point(309, 31)
        Me.GunaLabel1.Name = "GunaLabel1"
        Me.GunaLabel1.Size = New System.Drawing.Size(284, 46)
        Me.GunaLabel1.TabIndex = 0
        Me.GunaLabel1.Text = "NEW RENTAL"
        Me.GunaLabel1.TextRenderingHint = Guna.UI.WinForms.DrawingTextRenderingHint.SingleBitPerPixel
        '
        'btnClear
        '
        Me.btnClear.Animated = True
        Me.btnClear.AnimationHoverSpeed = 1.0!
        Me.btnClear.AnimationSpeed = 0.05!
        Me.btnClear.BackColor = System.Drawing.Color.Transparent
        Me.btnClear.BaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnClear.BorderColor = System.Drawing.Color.Black
        Me.btnClear.BorderSize = 2
        Me.btnClear.Cursor = System.Windows.Forms.Cursors.Hand
        Me.transitionSlide.SetDecoration(Me.btnClear, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.btnClear.DialogResult = System.Windows.Forms.DialogResult.None
        Me.btnClear.FocusedColor = System.Drawing.Color.Empty
        Me.btnClear.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClear.ForeColor = System.Drawing.Color.White
        Me.btnClear.Image = Nothing
        Me.btnClear.ImageOffsetX = 40
        Me.btnClear.ImageSize = New System.Drawing.Size(25, 25)
        Me.btnClear.Location = New System.Drawing.Point(1134, 31)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.OnHoverBaseColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnClear.OnHoverBorderColor = System.Drawing.Color.FromArgb(CType(CType(150, Byte), Integer), CType(CType(30, Byte), Integer), CType(CType(30, Byte), Integer))
        Me.btnClear.OnHoverForeColor = System.Drawing.Color.White
        Me.btnClear.OnHoverImage = Nothing
        Me.btnClear.OnPressedColor = System.Drawing.Color.Black
        Me.btnClear.Radius = 8
        Me.btnClear.Size = New System.Drawing.Size(210, 39)
        Me.btnClear.TabIndex = 73
        Me.btnClear.Text = "Reset"
        Me.btnClear.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.btnClear.TextOffsetX = 30
        '
        'timerHide
        '
        Me.timerHide.Interval = 1000
        '
        'timerSuccess
        '
        Me.timerSuccess.Interval = 3000
        '
        'transitionSlide
        '
        Me.transitionSlide.AnimationType = Guna.UI2.AnimatorNS.AnimationType.VertSlide
        Me.transitionSlide.Cursor = Nothing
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
        Me.transitionSlide.DefaultAnimation = Animation1
        Me.transitionSlide.Interval = 1
        Me.transitionSlide.TimeStep = 0.01!
        '
        'PrintReceiptPreviewDialog
        '
        Me.PrintReceiptPreviewDialog.AutoScrollMargin = New System.Drawing.Size(0, 0)
        Me.PrintReceiptPreviewDialog.AutoScrollMinSize = New System.Drawing.Size(0, 0)
        Me.PrintReceiptPreviewDialog.ClientSize = New System.Drawing.Size(400, 300)
        Me.transitionSlide.SetDecoration(Me.PrintReceiptPreviewDialog, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.PrintReceiptPreviewDialog.Enabled = True
        Me.PrintReceiptPreviewDialog.Icon = CType(resources.GetObject("PrintReceiptPreviewDialog.Icon"), System.Drawing.Icon)
        Me.PrintReceiptPreviewDialog.Name = "PrintReceiptPreviewDialog"
        Me.PrintReceiptPreviewDialog.Visible = False
        '
        'PrintReceiptDocument
        '
        '
        'FrmNewRental
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1369, 789)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.GunaLabel1)
        Me.Controls.Add(Me.GunaLinePanel1)
        Me.Controls.Add(Me.MainPanel)
        Me.transitionSlide.SetDecoration(Me, Guna.UI2.AnimatorNS.DecorationType.None)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "FrmNewRental"
        Me.Text = "FrmNewRental"
        Me.MainPanel.ResumeLayout(False)
        Me.groupConfirm.ResumeLayout(False)
        Me.groupConfirm.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents MainPanel As Guna.UI2.WinForms.Guna2GradientPanel
    Friend WithEvents GunaLinePanel1 As Guna.UI.WinForms.GunaLinePanel
    Friend WithEvents GunaLabel1 As Guna.UI.WinForms.GunaLabel
    Friend WithEvents groupConfirm As Guna.UI2.WinForms.Guna2GroupBox
    Friend WithEvents btnCheckout As Guna.UI.WinForms.GunaButton
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents lblRentalDuration As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents cmbPayment As Guna.UI2.WinForms.Guna2ComboBox
    Friend WithEvents lblCost As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents lblTotalCost As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnClear As Guna.UI.WinForms.GunaButton
    Friend WithEvents btnContinue As Guna.UI.WinForms.GunaButton
    Friend WithEvents timerHide As System.Windows.Forms.Timer
    Friend WithEvents dtpEndDate As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents dtpStartDate As Guna.UI.WinForms.GunaDateTimePicker
    Friend WithEvents lblDownpayment As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtDownpayment As Guna.UI.WinForms.GunaTextBox
    Friend WithEvents timerSuccess As System.Windows.Forms.Timer
    Friend WithEvents transitionSlide As Guna.UI2.WinForms.Guna2Transition
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents btnShowReceipt As Guna.UI.WinForms.GunaButton
    Friend WithEvents PrintReceiptPreviewDialog As System.Windows.Forms.PrintPreviewDialog
    Friend WithEvents PrintReceiptDocument As System.Drawing.Printing.PrintDocument
End Class
