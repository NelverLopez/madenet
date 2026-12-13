Imports Npgsql
Public Class frmagregar
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand

    Private Sub frmagregar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If CheckBoxAluminio.Checked = True Then
                Cargaraluminio()
            ElseIf CheckBoxAccesorios.Checked = True Then
                Cargaraccesorios()
            ElseIf CheckBoxVidrio.Checked = True Then
                CargarVidrio()
            Else

            End If

        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS.... en agregar" + ex.Message)

        End Try



    End Sub
    'accesorios
    Sub Cargaraccesorios()
        Dim dt As New DataTable
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id,codigo AS ""Código"",nombre as ""Nombre"", cant as ""Unidades"", color AS ""Color"",ligue ""Grupo que pertenece"",precio AS ""Precio"",""desc"" as ""Descripción del Accesorio""FROM ""DataBase_accesorios""", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using

            dgvinventario.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS accesorios ..." + ex.Message)
        End Try
    End Sub
    Sub consulta_accesorios(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT id,codigo AS ""Código"",nombre AS ""Nombre"",cant as ""Unidades"",color AS ""Color"",ligue as ""Grupo que pertenece"",precio AS ""Precio"",""desc"" as ""Descripción del Accesorio"" FROM ""DataBase_accesorios"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "') ", con)
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla accesorios: " + ex.ToString)

        End Try

    End Sub


    'fin de accesorios
    'Alumnio
    Sub Cargaraluminio()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT id,codigo AS ""Codigo"", nombre as ""Nombre"", cant as ""Cantidad que se utilizara"",precio AS ""Precio"",color AS""Color"",ligue ""Grupo que pertenece"", ""desc"" as ""Descripción del Material""FROM ""DataBase_materiales""", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvinventario.DataSource = dt

            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    Sub consulta_alumnio(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT id,codigo AS ""Codigo"",nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",precio AS ""Precio"",color AS""Color"",ligue ""Grupo que pertenece"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')", con)
            '("Select Clientes.Numero_Cedula as 'ID del Cliente',Placa,Nombre,Clientes.Tiempo_Total'Horas Totales',Tarifa from Clientes where Clientes.Nombre like'" & "%" + buscador + "%" & "' or Clientes.Placa  like'" & "%" + buscador + "%" & "' or Clientes.Numero_Cedula like'" & "%" + buscador + "%" & "'  order by Nombre", con)
            'lblbuscardor por descripcion 
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub

    'fin de aluminio


    'datos de vidrios
    Sub CargarVidrio()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",ligue""Categoría"",lamina AS ""Lamina metro cuadrado"",precio AS ""Precio"" FROM ""DataBase_tipovidrio""", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvinventario.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    Sub buscadorencrear(ByVal buscador As String, ByVal dgv As DataGridView)

        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",ligue""Categoría"",lamina AS ""Lamina metro cuadrado"",precio AS ""Precio"" FROM ""DataBase_tipovidrio""  WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "')", con)

            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    'fin de vidrios 
    'panel de busqueda
    Private Sub txtbox_search_TextChanged(sender As Object, e As EventArgs) Handles txtbox_search.TextChanged
        Try
            If CheckBoxAluminio.Checked = True Then
                consulta_alumnio(txtbox_search.Text, dgvinventario)


            ElseIf CheckBoxAccesorios.Checked = True Then
                Cargaraccesorios()
                consulta_accesorios(txtbox_search.Text, dgvinventario)

            ElseIf CheckBoxVidrio.Checked = True Then
                CargarVidrio()
                buscadorencrear(txtbox_search.Text, dgvinventario)

            Else

            End If

        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS.... en agregar" + ex.Message)

        End Try



    End Sub
    'boton para salir 
    Private Sub btn_salir_Click(sender As Object, e As EventArgs) Handles btn_salir.Click
        Dim repuesta As DialogResult
        repuesta = MessageBox.Show("¿Desea salir?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If repuesta = DialogResult.Yes Then
            Close()
        End If
    End Sub

    Private Sub CheckBoxAluminio_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAluminio.CheckedChanged
        Try
            If CheckBoxAluminio.Checked = True Then
                Cargaraluminio()
                cargarutilidad()
            ElseIf CheckBoxAccesorios.Checked = True Then
                Cargaraccesorios()
                cargarutilidad()
            ElseIf CheckBoxVidrio.Checked = True Then
                CargarVidrio()
                cargarutilidad()

            Else

            End If

        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS.... en agregar" + ex.Message)

        End Try
    End Sub

    Private Sub CheckBoxAccesorios_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAccesorios.CheckedChanged
        Try
            If CheckBoxAluminio.Checked = True Then
                Cargaraluminio()
                cargarutilidad()

            ElseIf CheckBoxAccesorios.Checked = True Then
                Cargaraccesorios()
                cargarutilidad()

            ElseIf CheckBoxVidrio.Checked = True Then
                CargarVidrio()
                cargarutilidad()
            Else

            End If

        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS.... en agregar" + ex.Message)

        End Try
    End Sub

    Private Sub CheckBoxVidrio_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxVidrio.CheckedChanged
        Try
            If CheckBoxAluminio.Checked = True Then
                Cargaraluminio()
                cargarutilidad()

            ElseIf CheckBoxAccesorios.Checked = True Then
                Cargaraccesorios()
                cargarutilidad()

            ElseIf CheckBoxVidrio.Checked = True Then
                CargarVidrio()
                cargarutilidad()

            Else

            End If

        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS.... en agregar" + ex.Message)

        End Try
    End Sub
    'dgv para cargar id
    Sub Marcador(sender As Object, e As DataGridViewCellEventArgs) Handles dgvinventario.CellClick
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvinventario.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString

            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub
    'dgv para hacer double clieck
    Private Sub dgvclientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvinventario.CellDoubleClick
        Try
            If CheckBoxAluminio.Checked = True Then
                Dim row, fila As DataGridViewRow
                Dim dato As Double
                dato = InputBox("Ingresa la medida que ocupa:", "Facturador")
                If e.RowIndex >= 0 Then
                    row = Me.dgvinventario.Rows(e.RowIndex)
                    Dim operacionresta, valorinventario, precio, preciofinal As Double
                    Dim nombre As String
                    valorinventario = row.Cells("Cantidad que se utilizara").Value.ToString
                    nombre = row.Cells("Nombre").Value.ToString
                    precio = row.Cells("Precio").Value.ToString
                    If dato > valorinventario Then
                        MessageBox.Show("No se cuentra suficiente material", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        If e.RowIndex >= 0 Then

                            fila = Me.dgvinventario.Rows(e.RowIndex)
                            operacionresta = valorinventario - dato * 1
                            Dim valorutiliad, porcentajeutilidad, utilidad, preciocalculado As Double
                            valorutiliad = Val(ComboBoxUtilidad.Text)
                            porcentajeutilidad = valorutiliad / 100
                            utilidad = precio * porcentajeutilidad
                            preciocalculado = precio + utilidad
                            preciofinal = dato * preciocalculado
                            con = New NpgsqlConnection(cadenaConexion)
                            con.Open()
                            cmd = New NpgsqlCommand("UPDATE ""DataBase_materiales"" SET cant=@cant WHERE id= " + lblid.Text, con)
                            cmd.Parameters.AddWithValue("@cant", operacionresta)
                            cmd.ExecuteNonQuery()
                            Cargaraluminio()
                            con.Close()
                            frmcotizar.dgvlineas.Rows.Add(nombre, dato, preciofinal)
                            Me.Close()
                            frmcotizar.GroupBoxLineascondesglose.Show()
                            frmcotizar.calculandosubtotal()
                            MessageBox.Show("Se agrego el material", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        End If
                    End If

                    'inventario restar



                End If


            ElseIf CheckBoxAccesorios.Checked = True Then
                Dim row, fila As DataGridViewRow
                Dim dato As Double
                dato = InputBox("Ingresa la medida que ocupa:", "Facturador")
                If e.RowIndex >= 0 Then
                    row = Me.dgvinventario.Rows(e.RowIndex)
                    Dim operacionresta, valorinventario, precio, preciofinal As Double
                    Dim nombre As String
                    valorinventario = row.Cells("Unidades").Value.ToString
                    nombre = row.Cells("Nombre").Value.ToString
                    precio = row.Cells("Precio").Value.ToString
                    If dato > valorinventario Then
                        MessageBox.Show("No se cuentra suficiente material", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        If e.RowIndex >= 0 Then

                            fila = Me.dgvinventario.Rows(e.RowIndex)
                            operacionresta = valorinventario - dato * 1
                            Dim valorutiliad, porcentajeutilidad, utilidad, preciocalculado As Double
                            valorutiliad = Val(ComboBoxUtilidad.Text)
                            porcentajeutilidad = valorutiliad / 100
                            utilidad = precio * porcentajeutilidad
                            preciocalculado = precio + utilidad
                            preciofinal = dato * preciocalculado
                            con = New NpgsqlConnection(cadenaConexion)
                            con.Open()
                            cmd = New NpgsqlCommand("UPDATE ""DataBase_accesorios"" SET cant=@cant WHERE id= " + lblid.Text, con)
                            cmd.Parameters.AddWithValue("@cant", operacionresta)
                            cmd.ExecuteNonQuery()
                            Cargaraluminio()
                            con.Close()
                            frmcotizar.dgvlineas.Rows.Add(nombre, dato, preciofinal)
                            Me.Close()
                            frmcotizar.GroupBoxLineascondesglose.Show()
                            frmcotizar.calculandosubtotal()
                            MessageBox.Show("Se agrego el material", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        End If
                    End If
                End If

            ElseIf CheckBoxVidrio.Checked = True Then
                Dim row, fila As DataGridViewRow
                Dim dato As Double
                dato = InputBox("Ingresa la medida que ocupa:", "Facturador")
                If e.RowIndex >= 0 Then
                    row = Me.dgvinventario.Rows(e.RowIndex)
                    Dim operacionresta, valorinventario, precio, preciofinal As Double
                    Dim nombre As String
                    valorinventario = row.Cells("Lamina metro cuadrado").Value.ToString
                    nombre = row.Cells("Nombre").Value.ToString
                    precio = row.Cells("Precio").Value.ToString
                    If dato > valorinventario Then
                        MessageBox.Show("No se cuentra suficiente material", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Else
                        If e.RowIndex >= 0 Then

                            fila = Me.dgvinventario.Rows(e.RowIndex)
                            operacionresta = valorinventario - dato * 1
                            Dim valorutiliad, porcentajeutilidad, utilidad, preciocalculado As Double
                            valorutiliad = Val(ComboBoxUtilidad.Text)
                            porcentajeutilidad = valorutiliad / 100
                            utilidad = precio * porcentajeutilidad
                            preciocalculado = precio + utilidad
                            preciofinal = dato * preciocalculado
                            con = New NpgsqlConnection(cadenaConexion)
                            con.Open()
                            cmd = New NpgsqlCommand("UPDATE ""DataBase_tipovidrio"" SET lamina=@cant WHERE id= " + lblid.Text, con)
                            cmd.Parameters.AddWithValue("@cant", operacionresta)
                            cmd.ExecuteNonQuery()
                            Cargaraluminio()
                            con.Close()
                            frmcotizar.dgvlineas.Rows.Add(nombre, dato, preciofinal)
                            Me.Close()
                            frmcotizar.GroupBoxLineascondesglose.Show()
                            frmcotizar.calculandosubtotal()
                            MessageBox.Show("Se agrego el material", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        End If
                    End If
                End If
            End If



        Catch ex As Exception
            MsgBox("ERROR a la hora de agregar datos en frmagregar a facturador :" + ex.ToString)
        End Try
    End Sub
    'Utilidad
    Sub cargarutilidad()
        Try

            Dim ds1 As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim consultapaquete As String
            consultapaquete = "SELECT id, modificacion AS ""Utilidad"" FROM ""DataBase_configuracion"" WHERE nombre='" & lblUtilidad.Text & "'"

            con = New NpgsqlConnection(cadenaConexion)
            sqladaptador = New NpgsqlDataAdapter(consultapaquete, con)
            ds1 = New DataSet
            sqladaptador.Fill(ds1, "Utilidad")
            ComboBoxUtilidad.DataSource = ds1.Tables(0)
            ComboBoxUtilidad.DisplayMember = "Utilidad"
            ComboBoxUtilidad.SelectedIndex = -1

        Catch ex As Exception
            MsgBox("No se pudo cargar los datos del combo box al paquete" + ex.ToString)

        End Try
    End Sub
End Class