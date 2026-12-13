Imports Npgsql
Public Class frmfacturadorsettings
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmfacturadorsettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarUtilidades()
    End Sub
    'Configuracion de las utilidades codigo
    Sub CargarUtilidades()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id, modificacion AS ""Utilidad"" FROM ""DataBase_configuracion"" WHERE nombre='" & lblutilidad.Text & "'", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvutilidad.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub

    Private Sub btnutilidad_Click(sender As Object, e As EventArgs) Handles btnutilidad.Click
        GroupBoxUtilidad.Visible = True
        If GroupBoxUtilidad.Visible = True Then
            GroupBoxUtilidad.Visible = True
        End If
    End Sub
    Sub Marcador(sender As Object, e As DataGridViewCellEventArgs) Handles dgvutilidad.CellClick

        ButtonEliminar.Show()

        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvutilidad.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString



            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvTipo de vidrios" + ex.Message)
        End Try
    End Sub
    Function utilidadregistrada(ByVal nombre As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader


        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT modificacion,nombre FROM ""DataBase_configuracion"" WHERE LOWER(modificacion) LIKE LOWER('" & nombre & "')", con)
            dr = cmd.ExecuteReader
            If dr.Read Then
                resultado = True
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos a la hora de realizar la consulta de datos repetidos desc" + ex.ToString)
        End Try
        Return resultado
    End Function
    Sub limpiarinputsutilidad()
        TextBoxUtilidad.Clear()
    End Sub

    Private Sub ButtonAgregar_Click(sender As Object, e As EventArgs) Handles ButtonAgregar.Click
        If Me.ValidateChildren And TextBoxUtilidad.Text <> String.Empty Then
            If utilidadregistrada(TextBoxUtilidad.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try


                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO ""DataBase_configuracion"" (nombre,modificacion) VALUES (@nombre,@modificacion)", con)
                        cmd.Parameters.AddWithValue("@nombre", Me.lblutilidad.Text)
                        cmd.Parameters.AddWithValue("@modificacion", Me.TextBoxUtilidad.Text)

                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente los materiales")
                        CargarUtilidades()
                        con.Close()
                        limpiarinputsutilidad()

                    Catch ex As Exception
                        MsgBox("No se pudo conectar a la base de datos" + ex.ToString)
                    End Try
                End If
            Else
                MessageBox.Show("El registro ya estaba guardado", "No se pueden guardar datos iguales", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("No se admiten espacios vacios", "No se pueden dejar espacios Vacidos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub ButtonEliminar_Click(sender As Object, e As EventArgs) Handles ButtonEliminar.Click
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_configuracion"" WHERE id='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                CargarUtilidades()
                con.Close()
                limpiarinputsutilidad()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try
    End Sub




    'fin del codigo de las utilidades
End Class