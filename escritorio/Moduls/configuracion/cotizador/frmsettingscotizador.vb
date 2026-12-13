Imports Npgsql

Public Class frmsettingscotizador
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub


    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmsettingscotizador_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'configuracion de paquetes

        'fin configuracion de paquetes
    End Sub




    'paquetes configuracion
    Function paqueteregistrado(ByVal nombre As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader


        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT modificacion FROM ""DataBase_configuracion"" WHERE LOWER(modificacion) LIKE LOWER('" & "%" + nombre + "%" & "')  ", con)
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

    Sub CargarDatospaquete()

        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id, modificacion AS ""Nombre Paquete Ventana"" FROM ""DataBase_configuracion"" WHERE nombre='" & lblnombrepaquete.Text & "'", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvpaquetes.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    Sub Marcador(sender As Object, e As DataGridViewCellEventArgs) Handles dgvpaquetes.CellClick

        ButtonEliminar.Show()
        Buttonregistrarnombre.Hide()

        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvpaquetes.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString



            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvTipo de vidrios" + ex.Message)
        End Try
    End Sub

    Private Sub Buttonregistrarnombre_Click(sender As Object, e As EventArgs) Handles Buttonregistrarnombre.Click
        If Me.ValidateChildren And TextBoxnombrepaquete.Text <> String.Empty Then
            If paqueteregistrado(TextBoxnombrepaquete.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try


                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO ""DataBase_configuracion"" (nombre,modificacion) VALUES (@nombre,@modificacion)", con)
                        cmd.Parameters.AddWithValue("@nombre", Me.lblnombrepaquete.Text)
                        cmd.Parameters.AddWithValue("@modificacion", Me.TextBoxnombrepaquete.Text)
                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente los materiales")
                        CargarDatospaquete()
                        con.Close()
                        limpiarinputspaquetes()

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
    Sub limpiarinputspaquetes()
        TextBoxnombrepaquete.Clear()
        ButtonEliminar.Hide()
        Buttonregistrarnombre.Show()
    End Sub
    Private Sub ButtonEliminar_Click(sender As Object, e As EventArgs) Handles ButtonEliminar.Click
        Try
            'btnpaquete.Hide()
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_configuracion"" WHERE id='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                CargarDatospaquete()
                con.Close()
                limpiarinputspaquetes()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try
    End Sub

    Private Sub btnpaquete_Click(sender As Object, e As EventArgs) Handles btnpaquete.Click
        GroupBoxPaquetes.Visible = True
        CargarDatospaquete()
        If GroupBoxPaquetes.Visible = True Then
            'GroupBoxCategoria.Visible = False
            GroupBoxPaquetes.Visible = True

        End If
    End Sub

    Private Sub TextBoxnombrepaquete_TextChanged(sender As Object, e As EventArgs) Handles TextBoxnombrepaquete.TextChanged
        Buttonregistrarnombre.Show()
        ButtonEliminar.Hide()
    End Sub

    Private Sub GroupBoxPaquetes_Enter(sender As Object, e As EventArgs) Handles GroupBoxPaquetes.Enter

    End Sub

    'fin de la configuracion de paquetes

End Class