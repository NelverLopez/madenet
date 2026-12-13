Imports System.Security.Cryptography
Imports System.Text
Imports Npgsql
Public Class frmadmin
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    'variables
    Dim ds1 As DataSet

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmadmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatosusuario()


    End Sub




    Public Sub CargarDatosusuario()
        Try

            Dim dt As New DataTable
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()

            Using adaptador As New NpgsqlDataAdapter("Select ID,""Nombre"", ""Apellido"", ""Usuario"", ""idTipoUser"" From ""DataBase_usuarios""", con)
                adaptador.Fill(dt)
            End Using
            dgvUSERS.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    'Función para mostrar los datos en los campos cuando le damos click a alguna fila del DGV marcacion
    Private Sub dgvUsuarios_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvUSERS.CellClick
        btneliminar.Show()
        btnmodificar.Show()
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvUSERS.Rows(e.RowIndex)
                txtboxID.Text = row.Cells("id").Value.ToString
                txtboxName.Text = row.Cells("Nombre").Value.ToString
                txtboxLastname.Text = row.Cells("Apellido").Value.ToString
                txtBoxUser.Text = row.Cells("Usuario").Value.ToString
                ComboBoxPermisos.Text = row.Cells("idTipoUser").Value.ToString
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub AgregarUser_Click(sender As Object, e As EventArgs) Handles btnAgregarUser.Click
        Dim dt As New DataTable
        Dim rol As Integer
        rol = Val(ComboBoxPermisos.Text)
        Try
            If txtboxPW.Text <> String.Empty Then

                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("INSERT INTO ""DataBase_usuarios""(""Nombre"",""Apellido"",""Usuario"",""Contraseña"",""idTipoUser"") VALUES (@nombre,@apellido,@usuario,@password,@idTipoUser)", con)
                cmd.Parameters.AddWithValue("@nombre", Me.txtboxName.Text)
                cmd.Parameters.AddWithValue("@apellido", Me.txtboxLastname.Text)
                cmd.Parameters.AddWithValue("@usuario", Me.txtBoxUser.Text)
                cmd.Parameters.AddWithValue("@password", HashPassword(Me.txtboxPW.Text))
                cmd.Parameters.AddWithValue("@idTipoUser", rol)
                cmd.ExecuteNonQuery()
                MsgBox("Usuario Creado")
                CargarDatosusuario()
                con.Close()
                limpiarusuarioscleaninputs()
            Else
                MessageBox.Show("Escriba una contraseña para el usuario nuevo.", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Warning)

            End If


        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)
        End Try

    End Sub
    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click
        Dim dt As New DataTable
        Dim rol As Integer
        rol = Val(ComboBoxPermisos.Text)
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()

            ' Si la contraseña queda en blanco se conserva la que ya tenía
            Dim cambiaClave As Boolean = Me.txtboxPW.Text <> String.Empty
            cmd = New NpgsqlCommand("UPDATE ""DataBase_usuarios"" SET ""Nombre""=@nombre," &
                                    If(cambiaClave, """Contraseña""=@password,", "") &
                                    """Apellido""=@apellido,""idTipoUser""=@idTipoUser, ""Usuario""=@usuario WHERE id = @id", con)
            cmd.Parameters.AddWithValue("@nombre", Me.txtboxName.Text)
            cmd.Parameters.AddWithValue("@apellido", Me.txtboxLastname.Text)
            cmd.Parameters.AddWithValue("@usuario", Me.txtBoxUser.Text)
            If cambiaClave Then cmd.Parameters.AddWithValue("@password", HashPassword(Me.txtboxPW.Text))
            cmd.Parameters.AddWithValue("@id", CInt(txtboxID.Text))
            cmd.Parameters.AddWithValue("@idTipoUser", rol)
            cmd.ExecuteNonQuery()
            MsgBox("Usuario Modificado")
            CargarDatosusuario()
            con.Close()
            limpiarusuarioscleaninputs()

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)
        End Try
    End Sub
    Private Sub btnActualizar_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        CargarDatosusuario()
        btneliminar.Hide()
        btnmodificar.Hide()

    End Sub
    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_usuarios"" WHERE id = @id", con)
                cmd.Parameters.AddWithValue("@id", CInt(txtboxID.Text))
                cmd.ExecuteNonQuery()
                CargarDatosusuario()
                con.Close()
                limpiarusuarioscleaninputs()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try

    End Sub
    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs)
        limpiarusuarioscleaninputs()

    End Sub
    Sub limpiarusuarioscleaninputs()
        txtboxID.Text = ""
        txtboxName.Text = ""
        txtboxLastname.Text = ""
        txtBoxUser.Text = ""
        txtboxPW.Text = ""
        ComboBoxPermisos.Text = ""
        btneliminar.Hide()
        btnmodificar.Hide()
    End Sub
    Private Sub btnLC_Click(sender As Object, e As EventArgs) Handles btnLC.Click
        limpiarusuarioscleaninputs()
    End Sub

    Private Sub btnCloseS_Click(sender As Object, e As EventArgs)
        Me.GroupBoxConfUsuarios.Hide()

    End Sub

    Private Sub GroupBoxConfUsuarios_Enter(sender As Object, e As EventArgs) Handles GroupBoxConfUsuarios.Enter

    End Sub

    Private Sub UsuariosToolStripMenuItem_Click(sender As Object, e As EventArgs)
        Me.GroupBoxConfUsuarios.Show()
        CargarDatosusuario()
        limpiarusuarioscleaninputs()
        btneliminar.Hide()
        btnmodificar.Hide()

    End Sub


End Class