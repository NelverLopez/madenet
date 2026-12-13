Imports Npgsql
Public Class frmMateriales
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmMateriales_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
        limpiarinputs()
        conenctandoaseleciondeligue()
        numeroid()
    End Sub
    Private Sub hora_Tick(sender As Object, e As EventArgs) Handles horayfecha.Tick
        lblFecha.Text = DateTime.Now.ToShortDateString()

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
            consulta = "SELECT id as ""id"" FROM public.""DataBase_materiales"" order by id desc"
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

    'Buscador para los materiales
    Sub consulta_Dinamica(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT id,codigo AS ""Codigo"",nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",precio AS ""Precio"",color AS""Color"",ligue ""Grupo que pertenece"",""desc"" as ""Descripción del Material"",fecha AS ""Fecha Actualización"" FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')", con)
            '("Select Clientes.Numero_Cedula as 'ID del Cliente',Placa,Nombre,Clientes.Tiempo_Total'Horas Totales',Tarifa from Clientes where Clientes.Nombre like'" & "%" + buscador + "%" & "' or Clientes.Placa  like'" & "%" + buscador + "%" & "' or Clientes.Numero_Cedula like'" & "%" + buscador + "%" & "'  order by Nombre", con)
            'lblbuscardor por descripcion 
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla buscar aluminio consultadimaica: " + ex.ToString)

        End Try

    End Sub
    'conexiones Async la base de datos 
    Sub CargarDatos()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id,codigo AS ""Codigo"", nombre as ""Nombre"", cant as ""Cantidad que se utilizara"",precio AS ""Precio"",color AS""Color"",ligue ""Grupo que pertenece"", ""desc"" as ""Descripción del Material"",fecha AS ""Fecha Actualización""FROM ""DataBase_materiales""", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvMateriales.DataSource = dt
            dgvstockmateriales.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    'Registrar los productos a la base de datos
    Function materialregistradonombre(ByVal nombre As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT nombre FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + nombre + "%" & "') ", con)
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
    Function codigoregistrado(ByVal ligue As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT codigo FROM ""DataBase_materiales"" WHERE LOWER(codigo) LIKE LOWER('" & "%" + ligue + "%" & "')  ", con)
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




    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        CargarDatos()
        limpiarinputs()
        numeroid()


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
    'conectando cmbcolor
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
    'Dentro Dele datos para el formulario fromulario 
    Sub limpiarinputs()
        txtboxnombre.Text = ""
        txtboxdesc.Text = ""
        cantbox.Text = ""
        lblid.ResetText()
        btnregistrar.Enabled = False
        btneliminar.Enabled = False
        btneliminar.Hide()
        btnmodificar.Enabled = False
        txtbox_search.Text = ""
        cmboxligue.Text = ""
        txtboxcodigo.Clear()
        txtboxprecio.Clear()
        txtboxprecio.Text = ""
        btnregistrar.Show()
    End Sub

    Private Sub btnclear_Click(sender As Object, e As EventArgs) Handles btnclear.Click
        limpiarinputs()

    End Sub

    Private Sub btneliminar_Click(sender As Object, e As EventArgs) Handles btneliminar.Click
        'DELETE FROM public."DataBase_materiales" 'WHERE <condition>
        'Dim dt As New DataTable
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM ""DataBase_materiales"" WHERE id='" & lblid.Text & "'", con)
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


    'Seleccionar la linea dentro de un data grid view
    Sub Marcadorparaborrar(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMateriales.CellClick
        btneliminar.Enabled = True
        btneliminar.Show()
        btnregistrar.Enabled = False
        btnregistrar.Hide()
        btnmodificar.Enabled = True


        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvMateriales.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString
                If btnregistrar.Visible = False And btnmodificar.Visible = True And row.Cells("Codigo").Value.ToString <> String.Empty Then
                    Dim valorcodigo, buscarcaracter As String
                    buscarcaracter = "-"
                    Dim caracterpos, posmostrar As Integer
                    valorcodigo = row.Cells("Codigo").Value.ToString
                    caracterpos = InStr(1, valorcodigo, buscarcaracter) 'longitud donde se encuentra el caracter
                    'lencodigo = Len(valorcodigo) 'cuenta el tama;o del codigo{caracter}
                    posmostrar = valorcodigo.Substring(0, caracterpos - 1)
                    txtboxcodigo.Text = posmostrar
                Else
                    txtboxcodigo.Text = row.Cells("Codigo").Value.ToString
                End If
                txtboxnombre.Text = row.Cells("Nombre").Value.ToString
                cantbox.Text = row.Cells("Cantidad que se utilizara").Value.ToString
                cmboxligue.Text = row.Cells("Grupo que pertenece").Value.ToString
                txtboxprecio.Text = row.Cells("Precio").Value.ToString
                cmboxcolor.Text = row.Cells("Color").Value.ToString
                txtboxdesc.Text = row.Cells("Descripción del Material").Value.ToString

            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub
    'al hacer cambio se realiza la siguiente accion
    Private Sub txtboxdesc_TextChanged(sender As Object, e As EventArgs) Handles txtboxdesc.TextChanged
        If btneliminar.Enabled = False Then
            btnregistrar.Enabled = True
        Else
            btnregistrar.Enabled = False
        End If
    End Sub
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

    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txtbox_search.TextChanged
        consulta_Dinamica(txtbox_search.Text, dgvMateriales)
    End Sub

    'Data grid view stock 
    Sub buscadoraluminio(ByVal buscador As String, ByVal dgv As DataGridView)

        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT id,ligue AS ""Categoria"",nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",precio AS ""Precio"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "')", con)
            '("Select Clientes.Numero_Cedula as 'ID del Cliente',Placa,Nombre,Clientes.Tiempo_Total'Horas Totales',Tarifa from Clientes where Clientes.Nombre like'" & "%" + buscador + "%" & "' or Clientes.Placa  like'" & "%" + buscador + "%" & "' or Clientes.Numero_Cedula like'" & "%" + buscador + "%" & "'  order by Nombre", con)
            'lblbuscardor por descripcion 
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    Private Sub txtboxbuscarstock_TextChanged(sender As Object, e As EventArgs) Handles txtboxbuscarstock.TextChanged
        consulta_Dinamica(txtboxbuscarstock.Text, dgvstockmateriales)
    End Sub

    Private Sub RadioButtonagregarmaterial_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonagregarmaterial.CheckedChanged
        GroupBoxagregarmaterial.Visible = True
        GroupBoxagreardatos.Visible = False

    End Sub
    Private Sub RadioButtonagregarstock_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonagregarstock.CheckedChanged

        GroupBoxagregarmaterial.Visible = False
        GroupBoxagreardatos.Visible = True
    End Sub

    Sub Marcadorcambiarstock(sender As Object, e As DataGridViewCellEventArgs) Handles dgvstockmateriales.CellClick

        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvMateriales.Rows(e.RowIndex)
                lblid2.Text = row.Cells("id").Value.ToString
                lblcodigo.Text = row.Cells("Codigo").Value.ToString
                lblnombre.Text = row.Cells("Nombre").Value.ToString
                lblcolorstock1.Text = row.Cells("Color").Value.ToString
                lblcate.Text = row.Cells("Grupo que pertenece").Value.ToString
                lbldesc.Text = row.Cells("Descripción del Material").Value.ToString
                lblregistroviejo.Text = row.Cells("Cantidad que se utilizara").Value.ToString
                btnagregar.Visible = True
                cantbox.Enabled = False


            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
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
                    cmd = New NpgsqlCommand("UPDATE ""DataBase_materiales"" SET cant=@cant,fecha=@fecha WHERE ID= " + lblid2.Text, con)
                    cmd.Parameters.AddWithValue("@cant", operacion)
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
        lblcolorstock1.ResetText()
        lbldesc.ResetText()
        lblcate.ResetText()
        lblcolorstock1.ResetText()
        lblregistroviejo.ResetText()
        lbltotal.ResetText()
        txtboxagregarstok.Clear()

        btnagregar.Hide()
    End Sub
    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click
        agregarcodigo()
        Dim dt As New DataTable

        Dim mayus As String
        mayus = UCase(txtboxnombre.Text)
        Dim precio, cantidad As Double
        cantidad = Val(cantbox.Text)
        precio = Val(txtboxprecio.Text) * 1
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se modificara el registro seleccionado", "Esta seguro que desea modificar ese registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes And cmboxcolor.Text <> "" Then

                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("UPDATE ""DataBase_materiales"" SET codigo=@codigo,nombre=@nombre,cant=@cant,precio=@precio,color=@color,ligue=@ligue,""desc""=@desc WHERE id= " + lblid.Text, con)
                cmd.Parameters.AddWithValue("@codigo", Me.txtboxcodigo.Text)
                cmd.Parameters.AddWithValue("@nombre", mayus)
                cmd.Parameters.AddWithValue("@cant", cantidad)
                cmd.Parameters.AddWithValue("@precio", precio)
                cmd.Parameters.AddWithValue("@color", cmboxcolor.Text)
                cmd.Parameters.AddWithValue("@ligue", Me.cmboxligue.Text)
                cmd.Parameters.AddWithValue("@desc", Me.txtboxdesc.Text)
                cmd.ExecuteNonQuery()
                CargarDatos()
                con.Close()
                limpiarinputs()
                btnmodificar.Enabled = False
                MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el material adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Debe ingresar un color o se encuentran espacios vacidos ", "Hay un error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos,Update de Modificar Materiales porque:" + ex.ToString)
        End Try
    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnregistrar.Click

        If Me.ValidateChildren And txtboxnombre.Text <> String.Empty And txtboxdesc.Text <> String.Empty Then
            If codigoregistrado(txtboxcodigo.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult
                Dim mayus As String
                Dim fecha As Date
                fecha = lblFecha.Text
                mayus = UCase(txtboxnombre.Text)
                Dim precio, cantidad As Double
                cantidad = Val(cantbox.Text)
                precio = Val(txtboxprecio.Text)
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try
                        agregarcodigo()
                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO public.""DataBase_materiales"" (id,codigo,nombre,cant,precio,color,ligue,""desc"",fecha) VALUES (@id,@codigo,@nombre,@cant,@precio,@color,@ligue,@desc,@fecha)", con)
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Me.lblidincrementar.Text))
                        cmd.Parameters.AddWithValue("@codigo", Me.txtboxcodigo.Text)
                        cmd.Parameters.AddWithValue("@nombre", mayus)
                        cmd.Parameters.AddWithValue("@cant", cantidad)
                        cmd.Parameters.AddWithValue("@precio", precio)
                        cmd.Parameters.AddWithValue("@color", cmboxcolor.Text)
                        cmd.Parameters.AddWithValue("@ligue", Me.cmboxligue.Text)
                        cmd.Parameters.AddWithValue("@desc", Me.txtboxdesc.Text)
                        cmd.Parameters.AddWithValue("@fecha", fecha)
                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente los materiales")
                        CargarDatos()
                        con.Close()
                        limpiarinputs()
                        btnactualizar.Enabled = True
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
        numeroid()
    End Sub

    'Modificando que solo aparezcan numero y puntos en texbox
    Public Sub NumerosyDecimal(ByVal CajaTexto As Windows.Forms.TextBox, ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf e.KeyChar = "." And Not CajaTexto.Text.IndexOf(".") Then
            e.Handled = True
        ElseIf e.KeyChar = "." Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    Private Sub txtboxprecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxprecio.KeyPress
        NumerosyDecimal(txtboxprecio, e)
    End Sub
    Private Sub cantbox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles cantbox.KeyPress
        NumerosyDecimal(cantbox, e)
    End Sub

    Private Sub txtboxagregarstok_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxagregarstok.KeyPress
        NumerosyDecimal(txtboxagregarstok, e)
    End Sub

    Private Sub txtboxnombre_TextChanged(sender As Object, e As EventArgs) Handles txtboxnombre.TextChanged
        conenctandoacmbcolor()
    End Sub

    Private Sub txtboxagregarstok_TextChanged(sender As Object, e As EventArgs) Handles txtboxagregarstok.TextChanged
        btnagregar.Show()
    End Sub

    Private Sub txtboxprecio_TextChanged(sender As Object, e As EventArgs) Handles txtboxprecio.TextChanged
        'If txtboxcodigo.Text <> String.Empty And txtboxdesc.Text <> String.Empty Then

        '    Dim cadena As String
        '    cadena = dgvMateriales.CurrentRow.Cells(4).EditedFormattedValue.ToString
        '    cadena = Replace(cadena, ",", ".")

        '    txtboxprecio.Text = cadena 'Replace(",", ".")
        'Else
        '    txtboxprecio.Text = ""
        'End If


    End Sub


End Class