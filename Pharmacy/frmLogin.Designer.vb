<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        LblHeading = New Label()
        lblInstruction = New Label()
        lblRole = New Label()
        lblUsername = New Label()
        lblPassword = New Label()
        lblMessage = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        cboRole = New ComboBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        chkShowPassword = New CheckBox()
        btnLogin = New Button()
        pnlBrand = New Panel()
        pnlCard = New Panel()
        lblBrandTitle = New Label()
        lblBrandTagline = New Label()
        pnlBrand.SuspendLayout()
        pnlCard.SuspendLayout()
        SuspendLayout()
        ' 
        ' LblHeading
        ' 
        LblHeading.AutoSize = False
        LblHeading.Font = New Font("Segoe UI", 20.0!, FontStyle.Bold, GraphicsUnit.Point)
        LblHeading.ForeColor = Color.FromArgb(76, 29, 149)
        LblHeading.Location = New Point(40, 25)
        LblHeading.Name = "LblHeading"
        LblHeading.Size = New Size(320, 36)
        LblHeading.TabIndex = 9
        LblHeading.Text = "Welcome back"
        LblHeading.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblInstruction
        ' 
        lblInstruction.AutoSize = False
        lblInstruction.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
        lblInstruction.ForeColor = Color.FromArgb(109, 91, 166)
        lblInstruction.Location = New Point(40, 63)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.Size = New Size(320, 20)
        lblInstruction.TabIndex = 10
        lblInstruction.Text = "Sign in to continue"
        lblInstruction.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = False
        lblRole.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
        lblRole.ForeColor = Color.FromArgb(109, 91, 166)
        lblRole.Location = New Point(40, 99)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(320, 18)
        lblRole.TabIndex = 5
        lblRole.Text = "Role"
        lblRole.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = False
        lblUsername.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
        lblUsername.ForeColor = Color.FromArgb(109, 91, 166)
        lblUsername.Location = New Point(40, 171)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(320, 18)
        lblUsername.TabIndex = 6
        lblUsername.Text = "Username"
        lblUsername.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = False
        lblPassword.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
        lblPassword.ForeColor = Color.FromArgb(109, 91, 166)
        lblPassword.Location = New Point(40, 243)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(320, 18)
        lblPassword.TabIndex = 7
        lblPassword.Text = "Password"
        lblPassword.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMessage
        ' 
        lblMessage.AutoSize = False
        lblMessage.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
        lblMessage.ForeColor = Color.FromArgb(190, 18, 60)
        lblMessage.Location = New Point(40, 414)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(320, 22)
        lblMessage.TabIndex = 8
        lblMessage.Text = ""
        lblMessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(0, 0)
        Panel1.TabIndex = 12
        Panel1.Visible = False
        ' 
        ' Panel2
        ' 
        Panel2.Location = New Point(0, 0)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(0, 0)
        Panel2.TabIndex = 13
        Panel2.Visible = False
        ' 
        ' cboRole
        ' 
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList
        cboRole.Font = New Font("Segoe UI", 11.0!, FontStyle.Regular, GraphicsUnit.Point)
        cboRole.FormattingEnabled = True
        cboRole.Items.AddRange(New Object() {"Pharmacist"})
        cboRole.Location = New Point(40, 119)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(320, 35)
        cboRole.TabIndex = 0
        ' 
        ' txtUsername
        ' 
        txtUsername.BorderStyle = BorderStyle.FixedSingle
        txtUsername.Font = New Font("Segoe UI", 11.0!, FontStyle.Regular, GraphicsUnit.Point)
        txtUsername.Location = New Point(40, 191)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(320, 27)
        txtUsername.TabIndex = 1
        ' 
        ' txtPassword
        ' 
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Font = New Font("Segoe UI", 11.0!, FontStyle.Regular, GraphicsUnit.Point)
        txtPassword.Location = New Point(40, 263)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(320, 27)
        txtPassword.TabIndex = 2
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular, GraphicsUnit.Point)
        chkShowPassword.Location = New Point(40, 306)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(127, 19)
        chkShowPassword.TabIndex = 3
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(109, 40, 217)
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(76, 29, 149)
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold, GraphicsUnit.Point)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(40, 341)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(320, 44)
        btnLogin.TabIndex = 4
        btnLogin.Text = "Log in"
        btnLogin.UseVisualStyleBackColor = False
        '
        ' pnlBrand
        '
        pnlBrand.BackColor = Color.FromArgb(46, 16, 101)
        pnlBrand.Controls.Add(lblBrandTagline)
        pnlBrand.Controls.Add(lblBrandTitle)
        pnlBrand.Dock = DockStyle.Left
        pnlBrand.Location = New Point(0, 0)
        pnlBrand.Name = "pnlBrand"
        pnlBrand.Size = New Size(360, 560)
        pnlBrand.TabIndex = 14
        '
        ' pnlCard
        '
        pnlCard.BackColor = Color.White
        pnlCard.Controls.Add(LblHeading)
        pnlCard.Controls.Add(lblInstruction)
        pnlCard.Controls.Add(lblRole)
        pnlCard.Controls.Add(cboRole)
        pnlCard.Controls.Add(lblUsername)
        pnlCard.Controls.Add(txtUsername)
        pnlCard.Controls.Add(lblPassword)
        pnlCard.Controls.Add(txtPassword)
        pnlCard.Controls.Add(chkShowPassword)
        pnlCard.Controls.Add(btnLogin)
        pnlCard.Controls.Add(lblMessage)
        pnlCard.Location = New Point(430, 60)
        pnlCard.Name = "pnlCard"
        pnlCard.Size = New Size(400, 440)
        pnlCard.TabIndex = 15
        '
        ' lblBrandTitle
        '
        lblBrandTitle.AutoSize = False
        lblBrandTitle.Font = New Font("Segoe UI", 28.0!, FontStyle.Bold, GraphicsUnit.Point)
        lblBrandTitle.ForeColor = Color.White
        lblBrandTitle.Location = New Point(20, 230)
        lblBrandTitle.Name = "lblBrandTitle"
        lblBrandTitle.Size = New Size(320, 50)
        lblBrandTitle.TabIndex = 0
        lblBrandTitle.Text = "PharmaCare"
        lblBrandTitle.TextAlign = ContentAlignment.MiddleCenter
        '
        ' lblBrandTagline
        '
        lblBrandTagline.AutoSize = False
        lblBrandTagline.Font = New Font("Segoe UI", 11.0!, FontStyle.Regular, GraphicsUnit.Point)
        lblBrandTagline.ForeColor = Color.FromArgb(221, 214, 254)
        lblBrandTagline.Location = New Point(20, 284)
        lblBrandTagline.Name = "lblBrandTagline"
        lblBrandTagline.Size = New Size(320, 26)
        lblBrandTagline.TabIndex = 1
        lblBrandTagline.Text = "Stock, Expiry, Sales, Receipts"
        lblBrandTagline.TextAlign = ContentAlignment.MiddleCenter
        pnlBrand.ResumeLayout(False)
        pnlCard.ResumeLayout(False)
        ' 
        ' frmLogin
        ' 
        AcceptButton = btnLogin
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(245, 243, 255)
        ClientSize = New Size(900, 560)
        Controls.Add(Panel1)
        Controls.Add(Panel2)
        Controls.Add(pnlCard)
        Controls.Add(pnlBrand)
        Font = New Font("Segoe UI", 10.0!, FontStyle.Regular, GraphicsUnit.Point)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmLogin"
        ResumeLayout(False)
    End Sub

    Friend WithEvents LblHeading As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblMessage As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlBrand As Panel
    Friend WithEvents pnlCard As Panel
    Friend WithEvents lblBrandTitle As Label
    Friend WithEvents lblBrandTagline As Label
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnLogin As Button
End Class
