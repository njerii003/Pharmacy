Imports MySql.Data.MySqlClient

Public Class frmLogin

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cboRole.Items.AddRange(New Object() {"Admin", "Pharmacist", "Cashier"})
        cboRole.SelectedIndex = 0
        lblMessage.Text = ""
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        txtPassword.UseSystemPasswordChar = Not chkShowPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text) Then
            lblMessage.Text = "Enter your username and password."
            Return
        End If

        Try
            Dim sql As String = "SELECT user_id, full_name, role FROM users " &
                "WHERE username=@u AND password_hash=@p AND role=@r"
            Dim dt As DataTable = GetTable(sql,
                New MySqlParameter("@u", txtUsername.Text.Trim()),
                New MySqlParameter("@p", HashPassword(txtPassword.Text)),
                New MySqlParameter("@r", cboRole.Text))

            If dt.Rows.Count = 0 Then
                lblMessage.Text = "Wrong username, password or role."
                Return
            End If

            CurrentUserId = Convert.ToInt32(dt.Rows(0)("user_id"))
            CurrentUserName = Convert.ToString(dt.Rows(0)("full_name"))
            CurrentRole = Convert.ToString(dt.Rows(0)("role"))

            txtPassword.Clear()
            OpenForm(New frmDashboard(), Me)

        Catch ex As Exception
            Debug.WriteLine(ex.Message)
            lblMessage.Text = "Could not reach the database."
        End Try
    End Sub

End Class