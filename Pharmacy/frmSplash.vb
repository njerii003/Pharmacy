Imports System.Drawing.Drawing2D
Imports System.Threading.Tasks
Imports dotenv.net
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cmp

Public Class frmSplash

    Private dots As Integer = 0
    Private spinnerAngle As Single = 0

    Private Sub frmSplash_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.DoubleBuffered = True
        Me.KeyPreview = True
        tmrAnimation.Start()
    End Sub

    Private Async Sub frmSplash_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        Await TestDatabaseConnectionAsync()
    End Sub

    Private Sub tmrAnimation_Tick(sender As Object, e As EventArgs) Handles tmrAnimation.Tick
        dots = (dots + 1) Mod 4
        lblDots.Text = New String("."c, dots)
        spinnerAngle = (spinnerAngle + 6) Mod 360
        picSpinner.Invalidate()
    End Sub

    Private Sub picSpinner_Paint(sender As Object, e As PaintEventArgs) Handles picSpinner.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(10, 10, picSpinner.Width - 20, picSpinner.Height - 20)

        Using trackPen As New Pen(Color.FromArgb(40, 0, 0, 0), 6)
            g.DrawEllipse(trackPen, rect)
        End Using
        Using tealPen As New Pen(ColorTranslator.FromHtml("#0F766E"), 6)
            tealPen.StartCap = LineCap.Round
            tealPen.EndCap = LineCap.Round
            g.DrawArc(tealPen, rect, spinnerAngle, 100)
        End Using
        Using mintPen As New Pen(ColorTranslator.FromHtml("#99F6E4"), 6)
            mintPen.StartCap = LineCap.Round
            mintPen.EndCap = LineCap.Round
            g.DrawArc(mintPen, rect, spinnerAngle + 180, 45)
        End Using
    End Sub

    Private Async Function TestDatabaseConnectionAsync() As Task
        Dim sw As New Diagnostics.Stopwatch()
        sw.Start()

        Try
            lblStatus.Text = "Initializing System"
            lblCheck.Visible = False
            lblWelcome.Visible = False
            Await Task.Delay(600)

            lblStatus.Text = "Connecting to Database"
            Await Task.Delay(400)

            Global.dotenv.net.DotEnv.Load()

            Dim dbHost As String = Environment.GetEnvironmentVariable("DB_HOST")
            Dim dbUser As String = Environment.GetEnvironmentVariable("DB_USER")
            Dim dbPass As String = Environment.GetEnvironmentVariable("DB_PASS")
            Dim dbName As String = Environment.GetEnvironmentVariable("DB_NAME")
            Dim dbPort As String = Environment.GetEnvironmentVariable("DB_PORT")

            If String.IsNullOrEmpty(dbHost) OrElse String.IsNullOrEmpty(dbUser) Then
                Throw New Exception("Database settings are missing. Check your .env file.")
            End If

            Dim connectionString As String =
                $"Server={dbHost};Port={dbPort};Database={dbName};Uid={dbUser};Pwd={dbPass};AllowPublicKeyRetrieval=True;SslMode=Disabled;"

            Using connection As New MySqlConnection(connectionString)
                Await connection.OpenAsync()
            End Using

            Dim remaining As Integer = 2500 - CInt(sw.ElapsedMilliseconds)
            If remaining > 0 Then Await Task.Delay(remaining)

            tmrAnimation.Stop()
            lblDots.Visible = False
            lblStatus.Visible = False
            picSpinner.Visible = False
            lblCheck.Visible = True
            lblWelcome.Visible = True

            Await Task.Delay(1500)

            Me.Hide()
            Dim loginForm As New frmLogin()
            AddHandler loginForm.FormClosed, Sub(s, args) Me.Close()
            loginForm.Show()

        Catch ex As Exception
            tmrAnimation.Stop()
            picSpinner.Visible = False
            lblDots.Visible = False
            lblStatus.Text = "Connection Failed"
            Debug.WriteLine(ex.Message)

            MessageBox.Show(
                "Could not connect to the database. Make sure MySQL is running and your .env file is correct.",
                "Connection Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            Application.Exit()
        End Try
    End Function

    Private Sub frmSplash_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then Application.Exit()
    End Sub

End Class