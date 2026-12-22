Imports MySql.Data.MySqlClient
Imports dotenv.net
Imports System.Security.Cryptography
Imports System.Text

Public Module Db
    Public CurrentUserId As Integer
    Public CurrentUserName As String = ""
    Public CurrentRole As String = ""

    Private ReadOnly _environmentLock As New Object()
    Private _environmentLoaded As Boolean

    Public Function GetConnection() As MySqlConnection
        SyncLock _environmentLock
            If Not _environmentLoaded Then
                Global.dotenv.net.DotEnv.Load()
                _environmentLoaded = True
            End If
        End SyncLock

        Dim host As String = Environment.GetEnvironmentVariable("DB_HOST")
        Dim port As String = Environment.GetEnvironmentVariable("DB_PORT")
        Dim database As String = Environment.GetEnvironmentVariable("DB_NAME")
        Dim user As String = Environment.GetEnvironmentVariable("DB_USER")
        Dim password As String = Environment.GetEnvironmentVariable("DB_PASS")
        Dim connectionString As String = $"Server={host};Port={port};Database={database};Uid={user};Pwd={password};AllowPublicKeyRetrieval=True;SslMode=Disabled;"

        Return New MySqlConnection(connectionString)
    End Function

    Public Function GetTable(sql As String, ParamArray p() As MySqlParameter) As DataTable
        Dim table As New DataTable()

        Using connection As MySqlConnection = GetConnection()
            Using command As New MySqlCommand(sql, connection)
                If p IsNot Nothing Then
                    command.Parameters.AddRange(p)
                End If

                Using adapter As New MySqlDataAdapter(command)
                    adapter.Fill(table)
                End Using
            End Using
        End Using

        Return table
    End Function

    Public Function Run(sql As String, ParamArray p() As MySqlParameter) As Integer
        Using connection As MySqlConnection = GetConnection()
            Using command As New MySqlCommand(sql, connection)
                If p IsNot Nothing Then
                    command.Parameters.AddRange(p)
                End If

                connection.Open()
                Return command.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function Scalar(sql As String, ParamArray p() As MySqlParameter) As String
        Using connection As MySqlConnection = GetConnection()
            Using command As New MySqlCommand(sql, connection)
                If p IsNot Nothing Then
                    command.Parameters.AddRange(p)
                End If

                connection.Open()
                Dim result As Object = command.ExecuteScalar()
                If result Is Nothing OrElse result Is DBNull.Value Then
                    Return ""
                End If

                Return Convert.ToString(result)
            End Using
        End Using
    End Function

    Public Function HashPassword(plain As String) As String
        Using sha As SHA256 = SHA256.Create()
            Dim hash As Byte() = sha.ComputeHash(Encoding.UTF8.GetBytes(plain))
            Return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant()
        End Using
    End Function
End Module
