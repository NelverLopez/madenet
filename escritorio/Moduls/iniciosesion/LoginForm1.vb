Imports Npgsql

Public Class frmLogin
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub


    Sub borrarinputs()
        PasswordTextBox.Clear()
        UsernameTextBox.Clear()
    End Sub

    Private Sub Secure_Login_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        borrarinputs()
    End Sub

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click
        If UsernameTextBox.Text = String.Empty Or PasswordTextBox.Text = String.Empty Then
            MessageBox.Show("Escriba el usuario y la contraseña.", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim hashGuardado As String = Nothing
        Dim rol As Integer = 0
        Try
            Using con As New NpgsqlConnection(cadenaConexion)
                con.Open()
                Using cmd As New NpgsqlCommand("SELECT ""Contraseña"", ""idTipoUser"" FROM ""DataBase_usuarios"" WHERE ""Usuario"" = @usuario", con)
                    cmd.Parameters.AddWithValue("@usuario", UsernameTextBox.Text)
                    Using dr As NpgsqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            hashGuardado = dr.GetString(0)
                            rol = dr.GetInt32(1)
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos: " & ex.Message, "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try

        If Not VerificarPassword(PasswordTextBox.Text, hashGuardado) Then
            MessageBox.Show("Usuario o contraseña incorrectos.", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Error)
            PasswordTextBox.Clear()
            Exit Sub
        End If

        Dim bienvenida As String
        Select Case rol
            Case 4 : bienvenida = "Bienvenido, administrador."
            Case 3 : bienvenida = "Acceso a cotizador, facturador e inventarios."
            Case 2 : bienvenida = "Acceso a facturador y cotizador."
            Case 1 : bienvenida = "Acceso a inventarios."
            Case Else
                MessageBox.Show("El usuario no tiene un rol asignado.", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
        End Select

        MessageBox.Show(bienvenida, "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.Hide()
        frmdasprincipal.lblnumerol.Text = rol
        frmdasprincipal.ShowDialog()
        ' Al cerrar el panel principal se vuelve a esta pantalla (cerrar sesión)
        borrarinputs()
        Me.Show()
    End Sub

End Class
