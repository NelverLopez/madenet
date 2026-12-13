Imports Npgsql

Public Class frmaccesorios
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmaccesorios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        conenctandoaseleciondeligue()
        numeroid()
    End Sub
    'Numero Declare cotizacion realizar
    Private Sub numeroid()
        Try
            Dim consulta As String
            Dim ds As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim registro As Double
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'consulta = "Select Factura_Ventas.numero_factura as 'id' From Factura_Ventas order by id desc " '"Select Factura_Ventas.numero_factura as ID from Factura_Ventas order by ID desc limit 1"
            consulta = "SELECT  id as ""id"" FROM public.""DataBase_accesorios"" order by id desc"
            sqladaptador = New NpgsqlDataAdapter(consulta, con)
            ds = New DataSet
            sqladaptador.Fill(ds, "Factura")
            registro = ds.Tables("Factura").Rows.Count
            If registro <> 0 Then
                lblidincrementar.Text = ds.Tables("Factura").Rows(0).Item("id") + 1
                con.Close()
            Else
                lblidincrementar.Text = 1
                con.Close()
            End If
        Catch ex As Exception
            MsgBox("No se pudo cargar el consecutivo id Factura" + ex.ToString)
        End Try
    End Sub


    'conexiones Async la base de datos 
    Sub CargarDatos()
        Dim dt As New DataTable
        Try
            btnmodificar.Enabled = False
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id,codigo AS ""Código"",nombre as ""Nombre"", cant as ""Unidades"", color AS ""Color"",ligue ""Grupo que pertenece"",precio AS ""Precio"",""desc"" as ""Descripción del Accesorio"",fecha AS ""Fecha"" FROM ""DataBase_accesorios""", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvAccesorios.DataSource = dt
            dgvstockaccesorios.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS accesorios ..." + ex.Message)
        End Try
    End Sub
    'buscador de accesorios
    Sub consulta_Dinamica(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT id,codigo AS ""Código"",nombre AS ""Nombre"",cant as ""Unidades"",color AS ""Color"",ligue as ""Grupo que pertenece"",precio AS ""Precio"",""desc"" as ""Descripción del Accesorio"",fecha AS ""Fecha"" FROM ""DataBase_accesorios"" WHERE LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "') ", con)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla accesorios: " + ex.ToString)

        End Try

    End Sub
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txtbox_search.TextChanged
        consulta_Dinamica(txtbox_search.Text, dgvAccesorios)
    End Sub

    Function accesoriocolor(ByVal ligue As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader


        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT ligue FROM ""DataBase_accesorios"" WHERE LOWER(color) LIKE LOWER('" & "%" + ligue + "%" & "')  ", con)
            dr = cmd.ExecuteReader
            If dr.Read Then
                resultado = True
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos a la hora de realizar la consulta de datos repetidos Nombre" + ex.ToString)
        End Try
        Return resultado
    End Function
    Function accesorioregistradonombre(ByVal nombre As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader


        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT nombre FROM ""DataBase_accesorios"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + nombre + "%" & "')  ", con)
            dr = cmd.ExecuteReader
            If dr.Read Then
                resultado = True
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos a la hora de realizar la consulta de datos repetidos Nombre" + ex.ToString)
        End Try
        Return resultado
    End Function

    Sub agregarcodigo()
        Dim valorcodigo, valorcmbcolor, agregar, agregar2, buscarcaracter, encontrado As String
        buscarcaracter = "-"
        If txtboxcodigo.Text <> String.Empty Then
            valorcodigo = txtboxcodigo.Text
            valorcmbcolor = cmboxcolor.Text
            encontrado = InStr(1, valorcmbcolor, buscarcaracter)
            If encontrado <> 0 Then
                agregar = valorcodigo & "-" & valorcmbcolor.Substring(0, 2) & valorcmbcolor.Substring(encontrado, 2)
                If cmboxcolor.Text <> String.Empty Then
                    txtboxcodigo.Text = agregar
                Else
                    txtboxcodigo.Text = valorcodigo


                End If
            Else
                If cmboxcolor.Text <> String.Empty Then
                    agregar2 = valorcodigo & "-" & valorcmbcolor.Substring(0, 2)
                    txtboxcodigo.Text = agregar2

                Else
                    txtboxcodigo.Text = valorcodigo


                End If
            End If
        End If

    End Sub

    Private Sub hora_Tick(sender As Object, e As EventArgs) Handles horayfecha.Tick
        lblFecha.Text = DateTime.Now.ToShortDateString()

    End Sub
    Sub limpiarinputs()
        txtboxnombre.Text = ""
        txtboxdesc.Text = ""
        cantbox.Text = 0
        cmboxligue.Text = ""
        txtboxprecio.Clear()
        txtboxcodigo.Clear()
        lblid.ResetText()
        btnIngresar.Enabled = False
        btneliminar.Enabled = False
        btneliminar.Hide()
        btnmodificar.Enabled = False
        txtbox_search.Text = ""
        cantbox.Enabled = False
        lblcantidad.Enabled = False
        cantbox.Enabled = True
    End Sub



    Private Sub btnIngresar_Click(sender As Object, e As EventArgs) Handles btnIngresar.Click
        If Me.ValidateChildren And txtboxnombre.Text <> String.Empty And txtboxdesc.Text <> String.Empty Then
            If accesorioregistradonombre(txtboxnombre.Text) = False Or accesoriocolor(cmboxcolor.Text) = False Then
                Dim mayus As String
                mayus = UCase(txtboxnombre.Text)
                Dim cantidad, precio As Double
                cantidad = Val(cantbox.Text)
                precio = Val(txtboxprecio.Text)
                Dim dt As New DataTable
                Dim fecha As Date
                fecha = lblFecha.Text
                Dim repuesta As DialogResult
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try
                        agregarcodigo()
                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO public.""DataBase_accesorios"" (id,codigo,nombre,cant,color,ligue,precio,""desc"",fecha) VALUES (@id,@codigo,@nombre,@cant,@color,@ligue,@precio,@desc,@fecha)", con)
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Me.lblidincrementar.Text))
                        cmd.Parameters.AddWithValue("@codigo", Me.txtboxcodigo.Text)
                        cmd.Parameters.AddWithValue("@nombre", mayus)
                        cmd.Parameters.AddWithValue("@cant", cantidad)
                        cmd.Parameters.AddWithValue("@color", Me.cmboxcolor.Text)
                        cmd.Parameters.AddWithValue("@ligue", Me.cmboxligue.Text)
                        cmd.Parameters.AddWithValue("@precio", precio)
                        cmd.Parameters.AddWithValue("@desc", Me.txtboxdesc.Text)
                        cmd.Parameters.AddWithValue("@fecha", fecha)

                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente los materiales")
                        CargarDatos()
                        con.Close()
                        limpiarinputs()
                        btnactualizar.Enabled = True
                        numeroid()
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
    Sub Marcadorparaborrar(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAccesorios.CellClick
        btneliminar.Enabled = True
        btneliminar.Show()
        btnIngresar.Enabled = False

        'cantbox.Enabled = False

        btnmodificar.Enabled = True
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvAccesorios.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString
                'If btnIngresar.Visible = False And btnmodificar.Visible = True And row.Cells("Código").Value.ToString <> String.Empty Then
                '    Dim valorcodigo, buscarcaracter As String
                '    buscarcaracter = "-"
                '    Dim caracterpos, posmostrar As Integer
                '    valorcodigo = row.Cells("Código").Value.ToString
                '    caracterpos = InStr(1, valorcodigo, buscarcaracter) 'longitud donde se encuentra el caracter
                '    'lencodigo = Len(valorcodigo) 'cuenta el tama;o del codigo{caracter}
                '    posmostrar = valorcodigo.Substring(0, caracterpos - 1)
                '    txtboxcodigo.Text = posmostrar
                'Else
                '    txtboxcodigo.Text = row.Cells("Código").Value.ToString
                'End If

                If btnIngresar.Enabled = False And btnmodificar.Visible = True And row.Cells("Código").Value.ToString <> String.Empty Then
                    Dim valorcodigo, buscarcaracter As String
                    buscarcaracter = "-"
                    Dim caracterpos, posmostrar As Integer
                    valorcodigo = row.Cells("Código").Value.ToString
                    caracterpos = InStr(1, valorcodigo, buscarcaracter) 'longitud donde se encuentra el caracter
                    'lencodigo = Len(valorcodigo) 'cuenta el tama;o del codigo{caracter}
                    posmostrar = valorcodigo.Substring(0, caracterpos - 1)
                    txtboxcodigo.Text = posmostrar
                Else
                    txtboxcodigo.Text = row.Cells("Código").Value.ToString
                End If


                'txtboxcodigo.Text = row.Cells("Código").Value.ToString
                txtboxnombre.Text = row.Cells("Nombre").Value.ToString
                cantbox.Text = row.Cells("Unidades").Value.ToString
                cmboxcolor.Text = row.Cells("Color").Value.ToString
                cmboxligue.Text = row.Cells("Grupo que pertenece").Value.ToString
                txtboxprecio.Text = row.Cells("Precio").Value.ToString
                txtboxdesc.Text = row.Cells("Descripción del Accesorio").Value.ToString

            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvAccesorios" + ex.Message)
        End Try
    End Sub
    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click

        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_accesorios"" WHERE id='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                CargarDatos()
                con.Close()
                limpiarinputs()
                numeroid()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try

    End Sub
    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click

        Dim null As Integer = 0
        Dim cantidad, precio As Double
        precio = Val(txtboxprecio.Text)
        cantidad = Val(cantbox.Text)
        Dim mayus As String
        mayus = UCase(txtboxnombre.Text)
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se modificara el registro seleccionado", "Esta seguro que desea modificar ese registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            agregarcodigo()
            If repuesta = DialogResult.Yes Then

                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("UPDATE ""DataBase_accesorios"" SET codigo=@codigo,nombre=@nombre,cant=@cant,color=@color,ligue=@ligue,precio=@precio,""desc""=@desc WHERE id= " + lblid.Text, con)
                cmd.Parameters.AddWithValue("@codigo", Me.txtboxcodigo.Text)
                cmd.Parameters.AddWithValue("@nombre", mayus)
                cmd.Parameters.AddWithValue("@cant", cantidad)
                cmd.Parameters.AddWithValue("@color", Me.cmboxcolor.Text)
                cmd.Parameters.AddWithValue("@ligue", Me.cmboxligue.Text)
                cmd.Parameters.AddWithValue("@precio", precio)
                cmd.Parameters.AddWithValue("@desc", Me.txtboxdesc.Text)
                cmd.ExecuteNonQuery()
                CargarDatos()
                con.Close()
                limpiarinputs()
                btnmodificar.Enabled = False
                MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el material adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos,Update de Modificar Materiales porque:" + ex.ToString)
        End Try
    End Sub
    Private Sub txtboxdesc_TextChanged(sender As Object, e As EventArgs) Handles txtboxdesc.TextChanged
        If btneliminar.Enabled = False Then
            btnIngresar.Enabled = True
        Else
            'btnIngresar.Enabled = False
        End If
    End Sub
    Sub conenctandoaseleciondeligue()
        Try

            Dim ds1 As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim consultapaquete As String
            consultapaquete = "SELECT modificacion FROM ""DataBase_configuracion"" WHERE nombre='" & lblcategoria.Text & "'"
            con = New NpgsqlConnection(cadenaConexion)
            sqladaptador = New NpgsqlDataAdapter(consultapaquete, con)
            ds1 = New DataSet
            sqladaptador.Fill(ds1, "modificacion")
            cmboxligue.DataSource = ds1.Tables(0)
            cmboxligue.DisplayMember = "modificacion"
            cmboxligue.SelectedIndex = -1

        Catch ex As Exception
            MsgBox("No se pudo cargar los datos del combo box al paquete" + ex.ToString)

        End Try
    End Sub
    Sub conenctandoacmbcolor()
        Try

            Dim ds1 As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim consultapaquete As String
            consultapaquete = "SELECT modificacion FROM ""DataBase_configuracion"" WHERE nombre='" & lblcolor.Text & "'"
            con = New NpgsqlConnection(cadenaConexion)
            sqladaptador = New NpgsqlDataAdapter(consultapaquete, con)
            ds1 = New DataSet
            sqladaptador.Fill(ds1, "modificacion")
            cmboxcolor.DataSource = ds1.Tables(0)
            cmboxcolor.DisplayMember = "modificacion"
            cmboxcolor.SelectedIndex = -1

        Catch ex As Exception
            MsgBox("No se pudo cargar los datos del combo box al paquete" + ex.ToString)

        End Try
    End Sub
    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        CargarDatos()
        limpiarinputs()

    End Sub

    Private Sub cantbox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cantbox.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub

    Private Sub txtboxprecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxprecio.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub

    Private Sub RadioButtoncrear_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtoncrear.CheckedChanged
        lblcolorstock1.Visible = True
        GroupBoxagreardatos.Visible = False
    End Sub
    'groubox agregar stock
    Sub busquedaaccesorios(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT id,codigo AS ""Código"",nombre AS ""Nombre"",cant AS ""Unidades"",color AS ""Color"",ligue as ""Grupo que pertenece"",precio AS ""Precio"",""desc"" as ""Descripción del Accesorio""FROM ""DataBase_accesorios"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR WHERE LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') OR  WHERE LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "') OR WHERE LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "') ", con)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla accesorios stock: " + ex.ToString)

        End Try

    End Sub
    Private Sub txtboxbuscarstock_TextChanged(sender As Object, e As EventArgs) Handles txtboxbuscarstock.TextChanged

        consulta_Dinamica(txtboxbuscarstock.Text, dgvstockaccesorios)
    End Sub
    Sub Marcadorcambiarstock(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstockaccesorios.CellClick
        btnagregar.Visible = True
        cantbox.Enabled = False
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvAccesorios.Rows(e.RowIndex)
                lblid2.Text = row.Cells("id").Value.ToString
                lblcodigo.Text = row.Cells("Código").Value.ToString
                lblnombre.Text = row.Cells("Nombre").Value.ToString
                lblcate.Text = row.Cells("Grupo que pertenece").Value.ToString
                lblcolorstock.Text = row.Cells("Color").Value.ToString
                lbldesc.Text = row.Cells("Descripción del Accesorio").Value.ToString
                lblregistroviejo.Text = row.Cells("Unidades").Value.ToString


            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub
    Sub limpiarinputsstock()
        lblid2.ResetText()
        lblnombre.ResetText()
        lblcolorstock.ResetText()
        lbldesc.ResetText()
        lblcate.ResetText()
        lblregistroviejo.ResetText()
        lbltotal.ResetText()
        txtboxagregarstok.Clear()

        btnagregar.Hide()
    End Sub



    Private Sub txtboxagregarstok_KeyPress(sender As Object, e As KeyPressEventArgs)
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub


    Private Sub RadioButtonaumentarstock_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonaumentarstock.CheckedChanged
        lblcolorstock1.Visible = False
        GroupBoxagreardatos.Visible = True
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click
        Dim operacion, cantidadactual, cantidadnueva As Double
        cantidadactual = Val(lblregistroviejo.Text)
        cantidadnueva = Val(txtboxagregarstok.Text)
        operacion = cantidadactual + cantidadnueva
        lbltotal.Text = operacion
        Dim fecha As Date
        fecha = lblFecha.Text
        If txtboxagregarstok.Text <> "" Then
            Dim dt As New DataTable
            Try
                Dim repuesta As DialogResult
                repuesta = MessageBox.Show("Se modificara el registro seleccionado", "Esta seguro que desea modificar ese registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                If repuesta = DialogResult.Yes Then

                    con = New NpgsqlConnection(cadenaConexion)
                    con.Open()
                    cmd = New NpgsqlCommand("UPDATE ""DataBase_accesorios"" SET cant=@cant,fecha=@fecha WHERE ID= " + lblid2.Text, con)
                    cmd.Parameters.AddWithValue("@cant", operacion)
                    cmd.Parameters.AddWithValue("@fecha", fecha)
                    cmd.ExecuteNonQuery()
                    CargarDatos()
                    con.Close()
                    MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el material adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    txtboxagregarstok.Clear()
                End If
            Catch ex As Exception
                MsgBox("No se pudo conectar a la base de datos,Update de Modificar Materiales en la parte de sumar cantidades porque:" + ex.ToString)
            End Try

        Else
            MessageBox.Show("No se admiten espacios vacios", "No se pueden dejar espacios Vacidos", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If
    End Sub

    Private Sub cantbox_TextChanged(sender As Object, e As EventArgs) Handles cantbox.TextChanged
        conenctandoacmbcolor()
    End Sub

    Private Sub txtboxnombre_TextChanged(sender As Object, e As EventArgs) Handles txtboxnombre.TextChanged
        conenctandoacmbcolor()
    End Sub
End Class