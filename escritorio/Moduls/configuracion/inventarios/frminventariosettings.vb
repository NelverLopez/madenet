Imports Npgsql

Public Class frminventariosettings
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub


    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand

    Private Sub frminventariosettings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatoscolor()
        cargardatoscategoria()

    End Sub
    'categoria settings
    'cargar datos de categoria
    Private Sub btnactualizarcategoria_Click(sender As Object, e As EventArgs) Handles btnactualizarcategoria.Click
        cargardatoscategoria()
        txtboxcategoria.Clear()
    End Sub
    Sub cargardatoscategoria() 'acmbiarnombre
        Dim dt As New DataTable
        Try
            btnagregar.Visible = True
            btnmodificar.Visible = False
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id, modificacion AS ""Categorias Agregadas""FROM ""DataBase_configuracion"" WHERE nombre='" & lblcategoria.Text & "'", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvcategorias.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    Function categoriaguardada(ByVal nombre As String) As Boolean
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
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnagregar.Click

        If Me.ValidateChildren And txtboxcategoria.Text <> String.Empty Then
            If categoriaguardada(txtboxcategoria.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try


                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO ""DataBase_configuracion"" (nombre,modificacion) VALUES (@nombre,@modificacion)", con)
                        cmd.Parameters.AddWithValue("@nombre", Me.lblcategoria.Text)
                        cmd.Parameters.AddWithValue("@modificacion", Me.txtboxcategoria.Text)

                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente los materiales")
                        cargardatoscategoria()
                        con.Close()
                        limpiarinputscategoria()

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
    Sub Marcadorcategoria(sender As Object, e As DataGridViewCellEventArgs) Handles dgvcategorias.CellClick
        btneliminar.Enabled = True
        btnmodificar.Visible = True
        btnagregar.Visible = False
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvcategorias.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString
                txtboxcategoria.Text = row.Cells("Categorias Agregadas").Value.ToString


            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub
    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_configuracion"" WHERE id='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                cargardatoscategoria()
                con.Close()
                limpiarinputscategoria()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try
    End Sub
    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se modificara el registro seleccionado", "Esta seguro que desea modificar ese registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then

                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("UPDATE ""DataBase_configuracion"" SET modificacion=@modi WHERE id= " + lblid.Text, con)
                cmd.Parameters.AddWithValue("@modi", Me.txtboxcategoria.Text)

                cmd.ExecuteNonQuery()
                cargardatoscategoria()
                con.Close()
                limpiarinputscategoria()
                btnmodificar.Enabled = False
                MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el material adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos,Update de Modificar Materiales porque:" + ex.ToString)
        End Try
    End Sub
    Sub limpiarinputscategoria()
        txtboxcategoria.Clear()

    End Sub




    'fin de categoria settings


    Function categoriaregistrada(ByVal nombre As String) As Boolean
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
    Private Sub btncoloragregar_Click(sender As Object, e As EventArgs) Handles btncoloragregar.Click
        If Me.ValidateChildren And TextBoxcolor.Text <> String.Empty Then
            If categoriaregistrada(TextBoxcolor.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try


                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO ""DataBase_configuracion"" (nombre,modificacion) VALUES (@nombre,@modificacion)", con)
                        cmd.Parameters.AddWithValue("@nombre", Me.lblcolor.Text)
                        cmd.Parameters.AddWithValue("@modificacion", Me.TextBoxcolor.Text)

                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente los materiales")
                        CargarDatoscolor()
                        con.Close()
                        limpiarinputs()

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
    Sub limpiarinputs()
        TextBoxcolor.Clear()
        btneleminar.Hide()


    End Sub
    Sub CargarDatoscolor()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id, modificacion AS ""Tipos de Color"" FROM ""DataBase_configuracion"" WHERE nombre='" & lblcolor.Text & "'", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvconfcolores.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub

    Private Sub btneleminar_Click(sender As Object, e As EventArgs) Handles btneleminar.Click
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_configuracion"" WHERE id='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                CargarDatoscolor()
                con.Close()
                limpiarinputs()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try
    End Sub
    Sub Marcadorparaborrar(sender As Object, e As DataGridViewCellEventArgs) Handles dgvconfcolores.CellClick

        btneleminar.Show()

        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvconfcolores.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString



            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvTipo de vidrios" + ex.Message)
        End Try
    End Sub

    Private Sub btninventario_Click(sender As Object, e As EventArgs) Handles btninventario.Click
        GroupBoxcolorvidrio.Visible = True
        If GroupBoxcolorvidrio.Visible = True Then
            GroupBoxCategoria.Visible = False
            GroupBoxcolorvidrio.Visible = True

        End If

    End Sub

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        CargarDatoscolor()
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        GroupBoxCategoria.Visible = True
        If GroupBoxCategoria.Visible = True Then
            GroupBoxCategoria.Visible = True
            GroupBoxcolorvidrio.Visible = False

        End If
    End Sub


End Class