<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSplash
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        components = New ComponentModel.Container()
        pnlTopAccent = New Panel()
        pnlBottomAccent = New Panel()
        tlpMain = New TableLayoutPanel()
        lblTitle = New Label()
        lblSubtitle = New Label()
        picSpinner = New PictureBox()
        lblCheck = New Label()
        flpStatus = New FlowLayoutPanel()
        lblStatus = New Label()
        lblDots = New Label()
        lblWelcome = New Label()
        tmrAnimation = New Timer(components)
        CType(picSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pnlTopAccent
        ' 
        pnlTopAccent.BackColor = ColorTranslator.FromHtml("#4C1D95")
        pnlTopAccent.Dock = DockStyle.Top
        pnlTopAccent.Height = 14
        pnlTopAccent.Name = "pnlTopAccent"
        ' 
        ' pnlBottomAccent
        ' 
        pnlBottomAccent.BackColor = ColorTranslator.FromHtml("#4C1D95")
        pnlBottomAccent.Dock = DockStyle.Bottom
        pnlBottomAccent.Height = 14
        pnlBottomAccent.Name = "pnlBottomAccent"
        ' 
        ' tlpMain
        ' 
        tlpMain.BackColor = Color.Transparent
        tlpMain.ColumnCount = 1
        tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        tlpMain.Dock = DockStyle.Fill
        tlpMain.Name = "tlpMain"
        tlpMain.RowCount = 6
        tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        tlpMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpMain.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 20.0F))
        ' 
        ' lblTitle
        ' 
        lblTitle.Anchor = AnchorStyles.None
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 32.0F, FontStyle.Bold, GraphicsUnit.Point)
        lblTitle.ForeColor = ColorTranslator.FromHtml("#4C1D95")
        lblTitle.Margin = New Padding(0, 8, 0, 0)
        lblTitle.Name = "lblTitle"
        lblTitle.Text = "PharmaCare"
        ' 
        ' lblSubtitle
        ' 
        lblSubtitle.Anchor = AnchorStyles.None
        lblSubtitle.AutoSize = True
        lblSubtitle.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point)
        lblSubtitle.ForeColor = ColorTranslator.FromHtml("#6D5BA6")
        lblSubtitle.Margin = New Padding(0, 2, 0, 8)
        lblSubtitle.Name = "lblSubtitle"
        lblSubtitle.Text = "Stock, Expiry, Sales, Receipts"
        ' 
        ' picSpinner
        ' 
        picSpinner.Anchor = AnchorStyles.None
        picSpinner.BackColor = Color.Transparent
        picSpinner.Margin = New Padding(0, 8, 0, 8)
        picSpinner.Name = "picSpinner"
        picSpinner.Size = New Size(80, 80)
        picSpinner.TabStop = False
        ' 
        ' lblCheck
        ' 
        lblCheck.Anchor = AnchorStyles.None
        lblCheck.AutoSize = True
        lblCheck.Font = New Font("Segoe UI", 48.0F, FontStyle.Regular, GraphicsUnit.Point)
        lblCheck.ForeColor = ColorTranslator.FromHtml("#065F46")
        lblCheck.Margin = New Padding(0, 8, 0, 8)
        lblCheck.Name = "lblCheck"
        lblCheck.Text = ChrW(&H2713)
        lblCheck.Visible = False
        ' 
        ' flpStatus
        ' 
        flpStatus.Anchor = AnchorStyles.None
        flpStatus.AutoSize = True
        flpStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink
        flpStatus.BackColor = Color.Transparent
        flpStatus.FlowDirection = FlowDirection.LeftToRight
        flpStatus.Margin = New Padding(0, 8, 0, 8)
        flpStatus.Name = "flpStatus"
        flpStatus.WrapContents = False
        flpStatus.Controls.Add(lblStatus)
        flpStatus.Controls.Add(lblDots)
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point)
        lblStatus.ForeColor = ColorTranslator.FromHtml("#1E1B4B")
        lblStatus.Margin = New Padding(0)
        lblStatus.Name = "lblStatus"
        lblStatus.Text = "Initializing System"
        ' 
        ' lblDots
        ' 
        lblDots.AutoSize = True
        lblDots.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular, GraphicsUnit.Point)
        lblDots.ForeColor = ColorTranslator.FromHtml("#1E1B4B")
        lblDots.Margin = New Padding(0)
        lblDots.Name = "lblDots"
        lblDots.Text = String.Empty
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Anchor = AnchorStyles.None
        lblWelcome.AutoSize = True
        lblWelcome.Font = New Font("Segoe UI", 14.0F, FontStyle.Regular, GraphicsUnit.Point)
        lblWelcome.ForeColor = ColorTranslator.FromHtml("#1E1B4B")
        lblWelcome.Margin = New Padding(0, 8, 0, 8)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Text = "Welcome to PharmaCare"
        lblWelcome.Visible = False
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' tlpMain controls
        ' 
        tlpMain.Controls.Add(lblTitle, 0, 1)
        tlpMain.Controls.Add(lblSubtitle, 0, 2)
        tlpMain.Controls.Add(picSpinner, 0, 3)
        tlpMain.Controls.Add(lblCheck, 0, 3)
        tlpMain.Controls.Add(flpStatus, 0, 4)
        tlpMain.Controls.Add(lblWelcome, 0, 4)
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = ColorTranslator.FromHtml("#F5F3FF")
        ClientSize = New Size(914, 480)
        Controls.Add(tlpMain)
        Controls.Add(pnlBottomAccent)
        Controls.Add(pnlTopAccent)
        DoubleBuffered = True
        FormBorderStyle = FormBorderStyle.None
        Name = "frmSplash"
        StartPosition = FormStartPosition.CenterScreen
        Text = "PharmaCare"

        CType(PicSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pnlTopAccent As Panel
    Friend WithEvents pnlBottomAccent As Panel
    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSubtitle As Label
    Friend WithEvents picSpinner As PictureBox
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblDots As Label
    Friend WithEvents lblCheck As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents flpStatus As FlowLayoutPanel
    Friend WithEvents tmrAnimation As Timer
End Class
