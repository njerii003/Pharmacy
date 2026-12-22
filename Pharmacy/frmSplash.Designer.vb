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
        ContextMenuStrip1 = New ContextMenuStrip(components)
        Label1 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        lblStatus = New Label()
        lblCheck = New Label()
        PicSpinner = New PictureBox()
        tmrAnimation = New Timer(components)
        lblDots = New Label()
        lblWelcome = New Label()
        CType(PicSpinner, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ContextMenuStrip1
        ' 
        ContextMenuStrip1.ImageScalingSize = New Size(24, 24)
        ContextMenuStrip1.Name = "ContextMenuStrip1"
        ContextMenuStrip1.Size = New Size(61, 4)
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sylfaen", 36.0F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.ForestGreen
        Label1.Location = New Point(266, 43)
        Label1.Name = "Label1"
        Label1.Size = New Size(424, 93)
        Label1.TabIndex = 1
        Label1.Text = "PharmaCare"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkMagenta
        Panel1.Location = New Point(12, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1072, 38)
        Panel1.TabIndex = 2
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.DarkMagenta
        Panel2.Location = New Point(30, 499)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1054, 37)
        Panel2.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.ForeColor = Color.ForestGreen
        Label2.Location = New Point(290, 142)
        Label2.Name = "Label2"
        Label2.Size = New Size(59, 25)
        Label2.TabIndex = 4
        Label2.Text = "Stock,"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.ForeColor = Color.ForestGreen
        Label3.Location = New Point(360, 142)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 25)
        Label3.TabIndex = 5
        Label3.Text = "Expiry,"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.ForeColor = Color.ForestGreen
        Label4.Location = New Point(440, 142)
        Label4.Name = "Label4"
        Label4.Size = New Size(56, 25)
        Label4.TabIndex = 6
        Label4.Text = "Sales,"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.ForeColor = Color.ForestGreen
        Label5.Location = New Point(524, 142)
        Label5.Name = "Label5"
        Label5.Size = New Size(77, 25)
        Label5.TabIndex = 7
        Label5.Text = "Receipts"
        ' 
        ' lblStatus
        ' 
        lblStatus.AutoSize = True
        lblStatus.ForeColor = Color.ForestGreen
        lblStatus.Location = New Point(388, 375)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(158, 25)
        lblStatus.TabIndex = 8
        lblStatus.Text = "Initializing System "
        ' 
        ' lblCheck
        ' 
        lblCheck.AutoSize = True
        lblCheck.ForeColor = Color.ForestGreen
        lblCheck.Location = New Point(321, 427)
        lblCheck.Name = "lblCheck"
        lblCheck.Size = New Size(344, 25)
        lblCheck.TabIndex = 10
        lblCheck.Text = "(hidden until connected:tick and welcome)"
        ' 
        ' PicSpinner
        ' 
        PicSpinner.Location = New Point(404, 235)
        PicSpinner.Name = "PicSpinner"
        PicSpinner.Size = New Size(80, 80)
        PicSpinner.TabIndex = 11
        PicSpinner.TabStop = False
        ' 
        ' tmrAnimation
        ' 
        tmrAnimation.Interval = 60
        ' 
        ' lblDots
        ' 
        lblDots.AutoSize = True
        lblDots.Location = New Point(576, 375)
        lblDots.Name = "lblDots"
        lblDots.Size = New Size(0, 25)
        lblDots.TabIndex = 12
        ' 
        ' lblWelcome
        ' 
        lblWelcome.AutoSize = True
        lblWelcome.ForeColor = Color.ForestGreen
        lblWelcome.Location = New Point(379, 471)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(209, 25)
        lblWelcome.TabIndex = 13
        lblWelcome.Text = "Welcome to Pharmacare "
        lblWelcome.Visible = False
        ' 
        ' frmSplash
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.Lavender
        ClientSize = New Size(1096, 548)
        FormBorderStyle = FormBorderStyle.None
        Controls.Add(lblWelcome)
        Controls.Add(lblDots)
        Controls.Add(PicSpinner)
        Controls.Add(lblCheck)
        Controls.Add(lblStatus)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Name = "frmSplash"
        Text = "frmSplash"

        Panel1.Left = (ClientSize.Width - Panel1.Width) \ 2
        Panel2.Left = (ClientSize.Width - Panel2.Width) \ 2

        Dim layoutGap As Integer = 20
        Dim subtitleGap As Integer = 12
        Dim subtitleWidth As Integer = Label2.Width + Label3.Width + Label4.Width + Label5.Width + (subtitleGap * 3)
        Dim groupHeight As Integer = Label1.Height + Label2.Height + PicSpinner.Height + lblStatus.Height + lblDots.Height + (layoutGap * 4)
        Dim groupTop As Integer = Panel1.Bottom + ((Panel2.Top - Panel1.Bottom - groupHeight) \ 2)
        Dim subtitleLeft As Integer = (ClientSize.Width - subtitleWidth) \ 2

        Label1.AutoSize = False
        Label1.Size = New Size(ClientSize.Width, Label1.Height)
        Label1.Location = New Point(0, groupTop)
        Label1.TextAlign = ContentAlignment.MiddleCenter
        groupTop += Label1.Height + layoutGap

        Label2.Location = New Point(subtitleLeft, groupTop)
        Label3.Location = New Point(Label2.Right + subtitleGap, groupTop)
        Label4.Location = New Point(Label3.Right + subtitleGap, groupTop)
        Label5.Location = New Point(Label4.Right + subtitleGap, groupTop)
        groupTop += Label2.Height + layoutGap

        PicSpinner.Size = New Size(80, 80)
        PicSpinner.Location = New Point((ClientSize.Width - 80) \ 2, groupTop)
        groupTop += PicSpinner.Height + layoutGap

        lblStatus.AutoSize = False
        lblStatus.Size = New Size(ClientSize.Width, lblStatus.Height)
        lblStatus.Location = New Point(0, groupTop)
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        groupTop += lblStatus.Height + layoutGap

        lblDots.AutoSize = False
        lblDots.Size = New Size(60, lblDots.Height)
        lblDots.Location = New Point((ClientSize.Width - 60) \ 2, groupTop)
        lblDots.TextAlign = ContentAlignment.MiddleCenter

        lblCheck.AutoSize = False
        lblCheck.Size = New Size(ClientSize.Width, lblCheck.Height)
        lblCheck.Location = New Point(0, PicSpinner.Top)
        lblCheck.TextAlign = ContentAlignment.MiddleCenter

        lblWelcome.AutoSize = False
        lblWelcome.Size = New Size(ClientSize.Width, lblWelcome.Height)
        lblWelcome.Location = New Point(0, lblStatus.Top)
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter

        CType(PicSpinner, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ContextMenuStrip1 As ContextMenuStrip
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents lblCheck As Label
    Friend WithEvents PicSpinner As PictureBox
    Friend WithEvents tmrAnimation As Timer
    Friend WithEvents lblDots As Label
    Friend WithEvents lblWelcome As Label
End Class