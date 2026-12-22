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
        btnNavDashboard = New Button()
        btnNavDrugs = New Button()
        btnNavStock = New Button()
        btnNavSales = New Button()
        btnNavReports = New Button()
        btnNavStaff = New Button()
        pnlMain = New Panel()
        lblGreeting = New Label()
        pnlCardLow = New Panel()
        lblLowStockTitle = New Label()
        lblLowStock = New Label()
        pnlCardExpiring = New Panel()
        lblExpiringTitle = New Label()
        lblExpiring = New Label()
        pnlCardSales = New Panel()
        lblSalesTitle = New Label()
        lblSalesToday = New Label()
        pnlCardReceipts = New Panel()
        lblReceiptsTitle = New Label()
        lblReceipts = New Label()
        btnNewSale = New Button()
        btnAddDrug = New Button()
        btnAddBatch = New Button()
        btnReportsTile = New Button()
        lblExpiringHeader = New Label()
        dgvExpiring = New DataGridView()
        lblBrand = New Label()
        pnlMenu = New Panel()
        lblSignedIn = New Label()
        pnlMain.SuspendLayout()
        pnlMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnNavDashboard
        ' 
        btnNavDashboard.BackColor = Color.FromArgb(167, 139, 250)
        btnNavDashboard.Dock = DockStyle.Top
        btnNavDashboard.FlatAppearance.BorderSize = 0
        btnNavDashboard.FlatStyle = FlatStyle.Flat
        btnNavDashboard.Font = New Font("Segoe UI", 10.0F)
        btnNavDashboard.ForeColor = Color.FromArgb(30, 10, 60)
        btnNavDashboard.Location = New Point(0, 60)
        btnNavDashboard.Name = "btnNavDashboard"
        btnNavDashboard.Padding = New Padding(15, 0, 0, 0)
        btnNavDashboard.Size = New Size(180, 40)
        btnNavDashboard.TabIndex = 6
        btnNavDashboard.Text = "Dashboard"
        btnNavDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnNavDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnNavDrugs
        ' 
        btnNavDrugs.BackColor = Color.FromArgb(46, 16, 101)
        btnNavDrugs.Dock = DockStyle.Top
        btnNavDrugs.FlatAppearance.BorderSize = 0
        btnNavDrugs.FlatStyle = FlatStyle.Flat
        btnNavDrugs.Font = New Font("Segoe UI", 10.0F)
        btnNavDrugs.ForeColor = Color.FromArgb(221, 214, 254)
        btnNavDrugs.Location = New Point(0, 100)
        btnNavDrugs.Name = "btnNavDrugs"
        btnNavDrugs.Padding = New Padding(15, 0, 0, 0)
        btnNavDrugs.Size = New Size(180, 40)
        btnNavDrugs.TabIndex = 7
        btnNavDrugs.Text = "Drugs"
        btnNavDrugs.TextAlign = ContentAlignment.MiddleLeft
        btnNavDrugs.UseVisualStyleBackColor = False
        ' 
        ' btnNavStock
        ' 
        btnNavStock.BackColor = Color.FromArgb(46, 16, 101)
        btnNavStock.Dock = DockStyle.Top
        btnNavStock.FlatAppearance.BorderSize = 0
        btnNavStock.FlatStyle = FlatStyle.Flat
        btnNavStock.Font = New Font("Segoe UI", 10.0F)
        btnNavStock.ForeColor = Color.FromArgb(221, 214, 254)
        btnNavStock.Location = New Point(0, 140)
        btnNavStock.Name = "btnNavStock"
        btnNavStock.Padding = New Padding(15, 0, 0, 0)
        btnNavStock.Size = New Size(180, 40)
        btnNavStock.TabIndex = 8
        btnNavStock.Text = "Stock"
        btnNavStock.TextAlign = ContentAlignment.MiddleLeft
        btnNavStock.UseVisualStyleBackColor = False
        ' 
        ' btnNavSales
        ' 
        btnNavSales.BackColor = Color.FromArgb(46, 16, 101)
        btnNavSales.Dock = DockStyle.Top
        btnNavSales.FlatAppearance.BorderSize = 0
        btnNavSales.FlatStyle = FlatStyle.Flat
        btnNavSales.Font = New Font("Segoe UI", 10.0F)
        btnNavSales.ForeColor = Color.FromArgb(221, 214, 254)
        btnNavSales.Location = New Point(0, 180)
        btnNavSales.Name = "btnNavSales"
        btnNavSales.Padding = New Padding(15, 0, 0, 0)
        btnNavSales.Size = New Size(180, 40)
        btnNavSales.TabIndex = 9
        btnNavSales.Text = "Sales"
        btnNavSales.TextAlign = ContentAlignment.MiddleLeft
        btnNavSales.UseVisualStyleBackColor = False
        ' 
        ' btnNavReports
        ' 
        btnNavReports.BackColor = Color.FromArgb(46, 16, 101)
        btnNavReports.Dock = DockStyle.Top
        btnNavReports.FlatAppearance.BorderSize = 0
        btnNavReports.FlatStyle = FlatStyle.Flat
        btnNavReports.Font = New Font("Segoe UI", 10.0F)
        btnNavReports.ForeColor = Color.FromArgb(221, 214, 254)
        btnNavReports.Location = New Point(0, 220)
        btnNavReports.Name = "btnNavReports"
        btnNavReports.Padding = New Padding(15, 0, 0, 0)
        btnNavReports.Size = New Size(180, 40)
        btnNavReports.TabIndex = 10
        btnNavReports.Text = "Reports"
        btnNavReports.TextAlign = ContentAlignment.MiddleLeft
        btnNavReports.UseVisualStyleBackColor = False
        ' 
        ' btnNavStaff
        ' 
        btnNavStaff.BackColor = Color.FromArgb(46, 16, 101)
        btnNavStaff.Dock = DockStyle.Top
        btnNavStaff.FlatAppearance.BorderSize = 0
        btnNavStaff.FlatStyle = FlatStyle.Flat
        btnNavStaff.Font = New Font("Segoe UI", 10.0F)
        btnNavStaff.ForeColor = Color.FromArgb(221, 214, 254)
        btnNavStaff.Location = New Point(0, 260)
        btnNavStaff.Name = "btnNavStaff"
        btnNavStaff.Padding = New Padding(15, 0, 0, 0)
        btnNavStaff.Size = New Size(180, 40)
        btnNavStaff.TabIndex = 11
        btnNavStaff.Text = "Staff"
        btnNavStaff.TextAlign = ContentAlignment.MiddleLeft
        btnNavStaff.UseVisualStyleBackColor = False
        ' 
        ' lblGreeting
        ' 
        lblGreeting.AutoSize = True
        lblGreeting.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblGreeting.ForeColor = ColorTranslator.FromHtml("#1E1B4B")
        lblGreeting.Location = New Point(24, 20)
        lblGreeting.Name = "lblGreeting"
        lblGreeting.Text = "Welcome, System Admin"
        ' 
        ' pnlCardLow
        ' 
        pnlCardLow.BackColor = ColorTranslator.FromHtml("#FEF3C7")
        pnlCardLow.BorderStyle = BorderStyle.None
        pnlCardLow.Controls.Add(lblLowStockTitle)
        pnlCardLow.Controls.Add(lblLowStock)
        pnlCardLow.Location = New Point(24, 70)
        pnlCardLow.Name = "pnlCardLow"
        pnlCardLow.Size = New Size(180, 90)
        ' 
        ' lblLowStockTitle
        ' 
        lblLowStockTitle.AutoSize = True
        lblLowStockTitle.Font = New Font("Segoe UI", 9.5F)
        lblLowStockTitle.ForeColor = ColorTranslator.FromHtml("#92400E")
        lblLowStockTitle.Location = New Point(12, 12)
        lblLowStockTitle.Name = "lblLowStockTitle"
        lblLowStockTitle.Text = "Low stock"
        ' 
        ' lblLowStock
        ' 
        lblLowStock.AutoSize = True
        lblLowStock.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblLowStock.ForeColor = ColorTranslator.FromHtml("#92400E")
        lblLowStock.Location = New Point(12, 38)
        lblLowStock.Name = "lblLowStock"
        lblLowStock.Text = "0"
        ' 
        ' pnlCardExpiring
        ' 
        pnlCardExpiring.BackColor = ColorTranslator.FromHtml("#FFE4E6")
        pnlCardExpiring.BorderStyle = BorderStyle.None
        pnlCardExpiring.Controls.Add(lblExpiringTitle)
        pnlCardExpiring.Controls.Add(lblExpiring)
        pnlCardExpiring.Location = New Point(220, 70)
        pnlCardExpiring.Name = "pnlCardExpiring"
        pnlCardExpiring.Size = New Size(180, 90)
        ' 
        ' lblExpiringTitle
        ' 
        lblExpiringTitle.AutoSize = True
        lblExpiringTitle.Font = New Font("Segoe UI", 9.5F)
        lblExpiringTitle.ForeColor = ColorTranslator.FromHtml("#9F1239")
        lblExpiringTitle.Location = New Point(12, 12)
        lblExpiringTitle.Name = "lblExpiringTitle"
        lblExpiringTitle.Text = "Expiring soon"
        ' 
        ' lblExpiring
        ' 
        lblExpiring.AutoSize = True
        lblExpiring.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblExpiring.ForeColor = ColorTranslator.FromHtml("#9F1239")
        lblExpiring.Location = New Point(12, 38)
        lblExpiring.Name = "lblExpiring"
        lblExpiring.Text = "0"
        ' 
        ' pnlCardSales
        ' 
        pnlCardSales.BackColor = ColorTranslator.FromHtml("#D1FAE5")
        pnlCardSales.BorderStyle = BorderStyle.None
        pnlCardSales.Controls.Add(lblSalesTitle)
        pnlCardSales.Controls.Add(lblSalesToday)
        pnlCardSales.Location = New Point(416, 70)
        pnlCardSales.Name = "pnlCardSales"
        pnlCardSales.Size = New Size(180, 90)
        ' 
        ' lblSalesTitle
        ' 
        lblSalesTitle.AutoSize = True
        lblSalesTitle.Font = New Font("Segoe UI", 9.5F)
        lblSalesTitle.ForeColor = ColorTranslator.FromHtml("#065F46")
        lblSalesTitle.Location = New Point(12, 12)
        lblSalesTitle.Name = "lblSalesTitle"
        lblSalesTitle.Text = "Today's sales"
        ' 
        ' lblSalesToday
        ' 
        lblSalesToday.AutoSize = True
        lblSalesToday.Font = New Font("Segoe UI", 16.0F, FontStyle.Bold)
        lblSalesToday.ForeColor = ColorTranslator.FromHtml("#065F46")
        lblSalesToday.Location = New Point(12, 38)
        lblSalesToday.Name = "lblSalesToday"
        lblSalesToday.Text = "KES 0.00"
        ' 
        ' pnlCardReceipts
        ' 
        pnlCardReceipts.BackColor = ColorTranslator.FromHtml("#EDE9FE")
        pnlCardReceipts.BorderStyle = BorderStyle.None
        pnlCardReceipts.Controls.Add(lblReceiptsTitle)
        pnlCardReceipts.Controls.Add(lblReceipts)
        pnlCardReceipts.Location = New Point(612, 70)
        pnlCardReceipts.Name = "pnlCardReceipts"
        pnlCardReceipts.Size = New Size(180, 90)
        ' 
        ' lblReceiptsTitle
        ' 
        lblReceiptsTitle.AutoSize = True
        lblReceiptsTitle.Font = New Font("Segoe UI", 9.5F)
        lblReceiptsTitle.ForeColor = ColorTranslator.FromHtml("#5B21B6")
        lblReceiptsTitle.Location = New Point(12, 12)
        lblReceiptsTitle.Name = "lblReceiptsTitle"
        lblReceiptsTitle.Text = "Receipts"
        ' 
        ' lblReceipts
        ' 
        lblReceipts.AutoSize = True
        lblReceipts.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblReceipts.ForeColor = ColorTranslator.FromHtml("#5B21B6")
        lblReceipts.Location = New Point(12, 38)
        lblReceipts.Name = "lblReceipts"
        lblReceipts.Text = "0"
        ' 
        ' btnNewSale
        ' 
        btnNewSale.BackColor = ColorTranslator.FromHtml("#0F766E")
        btnNewSale.FlatAppearance.BorderSize = 0
        btnNewSale.FlatStyle = FlatStyle.Flat
        btnNewSale.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnNewSale.ForeColor = Color.White
        btnNewSale.Location = New Point(24, 185)
        btnNewSale.Name = "btnNewSale"
        btnNewSale.Size = New Size(180, 44)
        btnNewSale.Text = "New sale"
        btnNewSale.UseVisualStyleBackColor = False
        ' 
        ' btnAddDrug
        ' 
        btnAddDrug.BackColor = ColorTranslator.FromHtml("#0F766E")
        btnAddDrug.FlatAppearance.BorderSize = 0
        btnAddDrug.FlatStyle = FlatStyle.Flat
        btnAddDrug.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnAddDrug.ForeColor = Color.White
        btnAddDrug.Location = New Point(220, 185)
        btnAddDrug.Name = "btnAddDrug"
        btnAddDrug.Size = New Size(180, 44)
        btnAddDrug.Text = "Add drug"
        btnAddDrug.UseVisualStyleBackColor = False
        ' 
        ' btnAddBatch
        ' 
        btnAddBatch.BackColor = ColorTranslator.FromHtml("#C2410C")
        btnAddBatch.FlatAppearance.BorderSize = 0
        btnAddBatch.FlatStyle = FlatStyle.Flat
        btnAddBatch.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnAddBatch.ForeColor = Color.White
        btnAddBatch.Location = New Point(416, 185)
        btnAddBatch.Name = "btnAddBatch"
        btnAddBatch.Size = New Size(180, 44)
        btnAddBatch.Text = "Add batch"
        btnAddBatch.UseVisualStyleBackColor = False
        ' 
        ' btnReportsTile
        ' 
        btnReportsTile.BackColor = ColorTranslator.FromHtml("#DB2777")
        btnReportsTile.FlatAppearance.BorderSize = 0
        btnReportsTile.FlatStyle = FlatStyle.Flat
        btnReportsTile.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnReportsTile.ForeColor = Color.White
        btnReportsTile.Location = New Point(612, 185)
        btnReportsTile.Name = "btnReportsTile"
        btnReportsTile.Size = New Size(180, 44)
        btnReportsTile.Text = "Reports"
        btnReportsTile.UseVisualStyleBackColor = False
        ' 
        ' lblExpiringHeader
        ' 
        lblExpiringHeader.AutoSize = True
        lblExpiringHeader.Font = New Font("Segoe UI", 11.0F, FontStyle.Bold)
        lblExpiringHeader.ForeColor = ColorTranslator.FromHtml("#4C1D95")
        lblExpiringHeader.Location = New Point(24, 252)
        lblExpiringHeader.Name = "lblExpiringHeader"
        lblExpiringHeader.Text = "Expiring Soon (Next 30 Days)"
        ' 
        ' dgvExpiring
        ' 
        dgvExpiring.AllowUserToAddRows = False
        dgvExpiring.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvExpiring.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvExpiring.BackgroundColor = Color.White
        dgvExpiring.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#4C1D95")
        dgvExpiring.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        dgvExpiring.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvExpiring.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#A78BFA")
        dgvExpiring.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#1E0A3C")
        dgvExpiring.EnableHeadersVisualStyles = False
        dgvExpiring.Location = New Point(24, 280)
        dgvExpiring.Name = "dgvExpiring"
        dgvExpiring.ReadOnly = True
        dgvExpiring.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvExpiring.Size = New Size(768, 250)
        ' 
        ' pnlMain
        ' 
        pnlMain.BackColor = ColorTranslator.FromHtml("#F5F3FF")
        pnlMain.Controls.Add(lblGreeting)
        pnlMain.Controls.Add(pnlCardLow)
        pnlMain.Controls.Add(pnlCardExpiring)
        pnlMain.Controls.Add(pnlCardSales)
        pnlMain.Controls.Add(pnlCardReceipts)
        pnlMain.Controls.Add(btnNewSale)
        pnlMain.Controls.Add(btnAddDrug)
        pnlMain.Controls.Add(btnAddBatch)
        pnlMain.Controls.Add(btnReportsTile)
        pnlMain.Controls.Add(lblExpiringHeader)
        pnlMain.Controls.Add(dgvExpiring)
        pnlMain.Dock = DockStyle.Fill
        pnlMain.Location = New Point(180, 0)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(896, 609)
        pnlMain.TabIndex = 5
        ' 
        ' lblBrand
        ' 
        lblBrand.BackColor = Color.Transparent
        lblBrand.Dock = DockStyle.Top
        lblBrand.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblBrand.ForeColor = Color.White
        lblBrand.Location = New Point(0, 0)
        lblBrand.Name = "lblBrand"
        lblBrand.Size = New Size(180, 60)
        lblBrand.TabIndex = 1
        lblBrand.Text = "PharmaCare"
        lblBrand.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlMenu
        ' 
        pnlMenu.BackColor = Color.FromArgb(46, 16, 101)
        pnlMenu.Controls.Add(btnNavStaff)
        pnlMenu.Controls.Add(btnNavReports)
        pnlMenu.Controls.Add(btnNavSales)
        pnlMenu.Controls.Add(btnNavStock)
        pnlMenu.Controls.Add(btnNavDrugs)
        pnlMenu.Controls.Add(btnNavDashboard)
        pnlMenu.Controls.Add(lblBrand)
        pnlMenu.Controls.Add(lblSignedIn)
        pnlMenu.Dock = DockStyle.Left
        pnlMenu.Location = New Point(0, 0)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(180, 609)
        pnlMenu.TabIndex = 0
        ' 
        ' lblSignedIn
        ' 
        lblSignedIn.Dock = DockStyle.Bottom
        lblSignedIn.Font = New Font("Segoe UI", 9.0F)
        lblSignedIn.ForeColor = Color.White
        lblSignedIn.Location = New Point(0, 569)
        lblSignedIn.Name = "lblSignedIn"
        lblSignedIn.Padding = New Padding(10, 0, 0, 0)
        lblSignedIn.Size = New Size(180, 40)
        lblSignedIn.TabIndex = 4
        lblSignedIn.Text = "System Admin (Admin)"
        lblSignedIn.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(11.0F, 28.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 243, 255)
        ClientSize = New Size(1076, 609)
        Controls.Add(pnlMain)
        Controls.Add(pnlMenu)
        Font = New Font("Segoe UI", 10.0F)
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmDashboard"
        pnlMain.ResumeLayout(False)
        pnlMenu.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents pnlMain As Panel
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblSignedIn As Label
    Friend WithEvents btnNavDashboard As Button
    Friend WithEvents btnNavDrugs As Button
    Friend WithEvents btnNavStock As Button
    Friend WithEvents btnNavSales As Button
    Friend WithEvents btnNavReports As Button
    Friend WithEvents btnNavStaff As Button
    Friend WithEvents lblGreeting As Label
    Friend WithEvents pnlCardLow As Panel
    Friend WithEvents lblLowStockTitle As Label
    Friend WithEvents lblLowStock As Label
    Friend WithEvents pnlCardExpiring As Panel
    Friend WithEvents lblExpiringTitle As Label
    Friend WithEvents lblExpiring As Label
    Friend WithEvents pnlCardSales As Panel
    Friend WithEvents lblSalesTitle As Label
    Friend WithEvents lblSalesToday As Label
    Friend WithEvents pnlCardReceipts As Panel
    Friend WithEvents lblReceiptsTitle As Label
    Friend WithEvents lblReceipts As Label
    Friend WithEvents btnNewSale As Button
    Friend WithEvents btnAddDrug As Button
    Friend WithEvents btnAddBatch As Button
    Friend WithEvents btnReportsTile As Button
    Friend WithEvents lblExpiringHeader As Label
    Friend WithEvents dgvExpiring As DataGridView
End Class
