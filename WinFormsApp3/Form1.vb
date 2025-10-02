Imports MySql.Data.MySqlClient
Imports Mysqlx.Coonection

Public Class Form1
    Dim CONN As MySqlConnection
    Dim COMMAND As MySqlCommand

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        CONN = New MySqlConnection()
        CONN.ConnectionString = "server=127.0.0.1;userid=root;password='';database=system"

        Try
            CONN.Open()

            Dim query As String = "INSERT INTO users (username,password) VALUES (@username,@password)"
            COMMAND = New MySqlCommand(query, CONN)
            COMMAND.Parameters.AddWithValue("@username", TextBox1.Text)
            COMMAND.Parameters.AddWithValue("@password", TextBox2.Text)

            Dim rowsAffected As Integer = COMMAND.ExecuteNonQuery()
            If rowsAffected > 0 Then
                MessageBox.Show("Data saved succesfully.")
            Else
                MessageBox.Show("Data insertion Failed.")
            End If
        Catch ex As Exception
            MsgBox(ex.Message)

        End Try
    End Sub
End Class
