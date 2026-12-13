Imports Npgsql
Public Class frmtipodevidrios
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmtipodevidrios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        conenctandoaseleciondeligue()
        numeroid()
    End Sub
    Sub CargarDatos()
        Dim dt As New DataTable
        txtboxlamina.Enabled = True
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",ligue""Categoría"",lamina AS ""Lamina metro cuadrado"",precio AS ""Precio"",""desc"" AS ""Descripción"",fecha AS ""Fecha Actualización"" FROM ""DataBase_tipovidrio""", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvvidrios.DataSource = dt
            dgvstocktipovidrio.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    Private Sub numeroid()
        Try
            Dim consulta As String
            Dim ds As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim registro As Double
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'consulta = "Select Factura_Ventas.numero_factura as 'id' From Factura_Ventas order by id desc " '"Select Factura_Ventas.numero_factura as ID from Factura_Ventas order by ID desc limit 1"
            consulta = "SELECT  id as ""id"" FROM public.""DataBase_tipovidrio"" order by id desc"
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
    Sub buscadorencrear(ByVal buscador As String, ByVal dgv As DataGridView)

        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",ligue""Categoría"",lamina AS ""Lamina metro cuadrado"",precio AS ""Precio"",""desc"" AS ""Descripción"", fecha AS ""Fecha Actualización"" FROM ""DataBase_tipovidrio""  WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "')", con)

            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    Private Sub txtboxbuscar_TextChanged(sender As Object, e As EventArgs) Handles txtboxbuscar.TextChanged
        buscadorencrear(txtboxbuscar.Text, dgvvidrios)
    End Sub
    Function tipodevidrioregistrado(ByVal nombre As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT nombre FROM ""DataBase_tipovidrio"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + nombre + "%" & "') ", con)
            dr = cmd.ExecuteReader
            If dr.Read Then
                resultado = True
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos a la hora de realizar la consulta de datos repetidos" + ex.ToString)
        End Try
        Return resultado
    End Function
    Function tipodecoloregistrado(ByVal nombre As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT color FROM ""DataBase_tipovidrio"" WHERE LOWER(color) LIKE LOWER('" & "%" + nombre + "%" & "') ", con)
            dr = cmd.ExecuteReader
            If dr.Read Then
                resultado = True
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos a la hora de realizar la consulta de datos repetidos" + ex.ToString)
        End Try
        Return resultado
    End Function
    Private Sub hora_Tick(sender As Object, e As EventArgs) Handles horayfecha.Tick
        lblFecha.Text = DateTime.Now.ToShortDateString()

    End Sub
    Private Sub btnregistrar_Click(sender As Object, e As EventArgs) Handles btnregistrar.Click
        If Me.ValidateChildren And txtboxtipodevidrio.Text <> String.Empty And txtboxprecio.Text <> String.Empty Then
            If tipodevidrioregistrado(txtboxtipodevidrio.Text) = False Or tipodecoloregistrado(cmboxcolor.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult
                Dim fecha As Date
                fecha = lblFecha.Text
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    agregarcodigo()
                    Try
                        Dim precio, lamina As Double
                        Dim mayus As String
                        mayus = UCase(txtboxtipodevidrio.Text)
                        lamina = Val(txtboxlamina.Text)
                        precio = Val(txtboxprecio.Text)
                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO ""DataBase_tipovidrio"" (id,codigo,nombre,color,ligue,lamina,precio,""desc"",fecha) VALUES (@id,@codigo,@nombre,@color,@ligue,@lamina,@precio,@desc,@fecha)", con)
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Me.lblidincrementar.Text))
                        cmd.Parameters.AddWithValue("@codigo", Me.txtboxcodigo.Text)
                        cmd.Parameters.AddWithValue("@nombre", mayus)
                        cmd.Parameters.AddWithValue("@color", Me.cmboxcolor.Text)
                        cmd.Parameters.AddWithValue("@ligue", Me.cmboxligue.Text)
                        cmd.Parameters.AddWithValue("@lamina", lamina)
                        cmd.Parameters.AddWithValue("@precio", precio)
                        cmd.Parameters.AddWithValue("@desc", txtboxdesc.Text)
                        cmd.Parameters.AddWithValue("@fecha", fecha)
                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente el tipo de vidrio")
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
    Sub Marcadorparaborrar(sender As Object, e As DataGridViewCellEventArgs) Handles dgvvidrios.CellClick


        btneliminar.Show()
        btnregistrar.Hide()
        btnmodificar.Enabled = True
        btnmodificar.Show()
        'txtboxlamina.Enabled = False
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvvidrios.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString
                If btnregistrar.Visible = False And btnmodificar.Visible = True And row.Cells("Código").Value.ToString <> String.Empty Then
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

                txtboxtipodevidrio.Text = row.Cells("Nombre").Value.ToString
                cmboxcolor.Text = row.Cells("Color").Value.ToString
                cmboxligue.Text = row.Cells("Categoría").Value.ToString
                txtboxlamina.Text = row.Cells("Lamina metro cuadrado").Value.ToString
                txtboxprecio.Text = row.Cells("Precio").Value.ToString
                txtboxdesc.Text = row.Cells("Descripción").Value.ToString



            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvTipo de vidrios" + ex.Message)
        End Try
    End Sub
    Sub limpiarinputs()
        txtboxprecio.Clear()
        txtboxtipodevidrio.Clear()
        txtboxcodigo.Clear()
        txtboxlamina.Clear()
        cmboxligue.Text = ""
        cmboxcolor.Text = ""
        btnmodificar.Hide()
        btneliminar.Hide()
        lblid.Text = ""
        txtboxdesc.Clear()
        btnregistrar.Show()


        CargarDatos()

    End Sub

    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        CargarDatos()
        limpiarinputs()

    End Sub

    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click
        Dim dt As New DataTable

        Try
            Dim mayus As String
            mayus = UCase(txtboxtipodevidrio.Text)


            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se modificara el registro seleccionado", "Esta seguro que desea modificar ese registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            agregarcodigo()
            If repuesta = DialogResult.Yes Then
                Dim precio, lamina As Double
                precio = Val(txtboxprecio.Text) * 1
                lamina = Val(txtboxlamina.Text)
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("UPDATE ""DataBase_tipovidrio"" SET codigo=@codigo,nombre=@nombre,color=@color,ligue=@ligue,lamina=@lamina,precio=@precio,""desc""=@desc WHERE id= " + lblid.Text, con)
                cmd.Parameters.AddWithValue("@codigo", Me.txtboxcodigo.Text)
                cmd.Parameters.AddWithValue("@nombre", mayus)
                cmd.Parameters.AddWithValue("@color", Me.cmboxcolor.Text)
                cmd.Parameters.AddWithValue("@ligue", Me.cmboxligue.Text)
                cmd.Parameters.AddWithValue("@lamina", lamina)
                cmd.Parameters.AddWithValue("@precio", precio)
                cmd.Parameters.AddWithValue("@desc", txtboxdesc.Text)
                cmd.ExecuteNonQuery()
                CargarDatos()
                con.Close()
                limpiarinputs()

                MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el tipo de vidrio adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos,Update de Modificar tipo de vidrio porque:" + ex.ToString)
        End Try
    End Sub



    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click


        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_tipovidrio"" WHERE id='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                CargarDatos()
                MessageBox.Show("Se elimino correctamente los datos", "Se elimino el tipo de vidrio adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)

                con.Close()
                limpiarinputs()
                numeroid()
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos a la hora de elimnar un tipo de vidrio" + ex.ToString)

        End Try
    End Sub



    Private Sub txtboxprecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxprecio.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub
    Private Sub txtboxlamina_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxlamina.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub

    'datagridview agregar stock
    Sub buscador(ByVal buscador As String, ByVal dgv As DataGridView)

        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",ligue""Categoría"",lamina AS ""Lamina metro cuadrado"",precio AS ""Precio"",""desc"" AS ""Descripción"",fecha  AS ""Fecha"" FROM ""DataBase_tipovidrio""  WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "')", con)

            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    Private Sub txtboxbuscarstock_TextChanged(sender As Object, e As EventArgs) Handles txtboxbuscarstock.TextChanged
        buscador(txtboxbuscarstock.Text, dgvstocktipovidrio)
    End Sub
    Sub Marcadorcambiarstock(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstocktipovidrio.CellClick
        btnagregar.Show()

        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvstocktipovidrio.Rows(e.RowIndex)
                lblid2.Text = row.Cells("ID").Value.ToString
                lblcodigo.Text = row.Cells("Código").Value.ToString
                lblnombre.Text = row.Cells("Nombre").Value.ToString
                lblstockcolor.Text = row.Cells("Color").Value.ToString
                lblcate.Text = row.Cells("Categoría").Value.ToString
                lbldesc.Text = row.Cells("Descripción").Value.ToString
                lblregistroviejo.Text = row.Cells("Lamina metro cuadrado").Value.ToString


            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub
    Private Sub RadioButtonagregar_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonagregar.CheckedChanged
        GroupBoxAgregar.Visible = True
        GroupBoxagreardatos.Visible = False

    End Sub

    Private Sub RadioButtonagregarstock_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonagregarstock.CheckedChanged
        GroupBoxAgregar.Visible = False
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
                    cmd = New NpgsqlCommand("UPDATE ""DataBase_tipovidrio"" SET lamina=@lamina,fecha=@fecha WHERE ID= " + lblid2.Text, con)
                    cmd.Parameters.AddWithValue("@lamina", operacion)
                    cmd.Parameters.AddWithValue("@fecha", fecha)
                    cmd.ExecuteNonQuery()
                    CargarDatos()
                    con.Close()
                    MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el material adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    limpiarinputsstock()
                End If
            Catch ex As Exception
                MsgBox("No se pudo conectar a la base de datos,Update de Modificar Materiales en la parte de sumar cantidades porque:" + ex.ToString)
            End Try

        Else
            MessageBox.Show("No se admiten espacios vacios", "No se pueden dejar espacios Vacidos", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End If
    End Sub
    Sub limpiarinputsstock()
        lblid2.ResetText()
        lblnombre.ResetText()
        lbldesc.ResetText()
        lblcate.ResetText()
        lblstockcolor.ResetText()
        lblregistroviejo.ResetText()
        lbltotal.ResetText()
        txtboxagregarstok.Clear()
        btnagregar.Hide()
    End Sub
    'conectando al cmb color los datos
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
    'conectando categoria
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
    'realizando codigo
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
    Private Sub txtboxcodigo_TextChanged(sender As Object, e As EventArgs) Handles txtboxcodigo.TextChanged


    End Sub

    Private Sub txtboxtipodevidrio_TextChanged(sender As Object, e As EventArgs) Handles txtboxtipodevidrio.TextChanged
        conenctandoacmbcolor()
    End Sub


End Class