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
        SuspendLayout()
        ' 
        ' LblHeading
        ' 
        LblHeading.AutoSize = True
        LblHeading.Location = New Point(428, 52)
        LblHeading.Name = "LblHeading"
        LblHeading.Size = New Size(107, 25)
        LblHeading.TabIndex = 0
        LblHeading.Text = "PharmaCare"
        ' 
        ' lblInstruction
        ' 
        lblInstruction.AutoSize = True
        lblInstruction.Location = New Point(428, 102)
        lblInstruction.Name = "lblInstruction"
        lblInstruction.Size = New Size(161, 25)
        lblInstruction.TabIndex = 1
        lblInstruction.Text = "Sign in to continue"
        ' 
        ' lblRole
        ' 
        lblRole.AutoSize = True
        lblRole.Location = New Point(82, 204)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(46, 25)
        lblRole.TabIndex = 2
        lblRole.Text = "Role"
        ' 
        ' lblUsername
        ' 
        lblUsername.AutoSize = True
        lblUsername.Location = New Point(82, 274)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(91, 25)
        lblUsername.TabIndex = 3
        lblUsername.Text = "Username"
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.Location = New Point(82, 342)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(87, 25)
        lblPassword.TabIndex = 4
        lblPassword.Text = "Password"
        ' 
        ' lblMessage
        ' 
        lblMessage.AutoSize = True
        lblMessage.Location = New Point(428, 486)
        lblMessage.Name = "lblMessage"
        lblMessage.Size = New Size(63, 25)
        lblMessage.TabIndex = 5
        lblMessage.Text = ""
        ' 
        ' Panel1
        ' 
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(973, 27)
        Panel1.TabIndex = 6
        ' 
        ' Panel2
        ' 
        Panel2.Location = New Point(12, 523)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(973, 26)
        Panel2.TabIndex = 7
        ' 
        ' cboRole
        ' 
        cboRole.FormattingEnabled = True
        cboRole.Items.AddRange(New Object() {"Pharmacist"})
        cboRole.Location = New Point(82, 232)
        cboRole.Name = "cboRole"
        cboRole.Size = New Size(182, 33)
        cboRole.TabIndex = 8
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(82, 308)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(150, 31)
        txtUsername.TabIndex = 9
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(82, 370)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(150, 31)
        txtPassword.TabIndex = 10
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Location = New Point(82, 407)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(162, 29)
        chkShowPassword.TabIndex = 11
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(408, 438)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(112, 34)
        btnLogin.TabIndex = 12
        btnLogin.Text = "Log in"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(973, 561)
        Controls.Add(btnLogin)
        Controls.Add(chkShowPassword)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(cboRole)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(lblMessage)
        Controls.Add(lblPassword)
        Controls.Add(lblUsername)
        Controls.Add(lblRole)
        Controls.Add(lblInstruction)
        Controls.Add(LblHeading)
        Name = "frmLogin"
        Text = "frmLogin"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LblHeading As Label
    Friend WithEvents lblInstruction As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents lblUsername As Label
    Friend WithEvents lblPassword As Label
    Friend WithEvents lblMessage As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents cboRole As ComboBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents btnLogin As Button
End Class
