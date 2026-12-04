Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboRole.SelectedIndex = 0          ' defaults to "Pharmacist"
        lblMessage.Text = ""
        Me.AcceptButton = btnLogin         ' Enter key presses Log in
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) _
            Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text

        If username = "" OrElse password = "" Then
            ShowMessage("Please enter your username and password.", False)
            Return
        End If

        If AuthenticateUser(cboRole.Text, username, password) Then
            ShowMessage("Login successful.", True)
            ' TODO: open your main form, e.g.
            ' Dim main As New frmMain()
            ' main.Show()
            ' Me.Hide()
        Else
            ShowMessage("Invalid role, username or password.", False)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    ' Placeholder check. Replace with a database lookup once your database is set up.
    Private Function AuthenticateUser(role As String, username As String, password As String) As Boolean
        Return role = "Pharmacist" AndAlso username = "admin" AndAlso password = "1234"
    End Function

    Private Sub ShowMessage(text As String, success As Boolean)
        lblMessage.Text = text
        lblMessage.ForeColor = If(success, Color.MediumSeaGreen, Color.IndianRed)
    End Sub

End Class