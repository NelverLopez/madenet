Imports Npgsql

Public Class frmclientes2
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmclientes2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RadioButtonbuscarclientes.Checked = True
        If RadioButtonbuscarclientes.Checked = True Then
            CargarDatos()
            btnelminar.Enabled = False
            btnagregar.Enabled = True

        End If
    End Sub




    'Cargando datos de la base datos
    Sub CargarDatos()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT nombre as ""Nombre"",tipocedula as ""Tipo de cédula"",cedula as ""Numero de Cédula"",email as ""Correo Elctrónico"",telefono1 AS ""Numero de Teléfono"",telefono2 as ""Numero de Celular"",direccioncliente as ""Dirección del lugar"",ID FROM public.db_cotizar_clientes", con)
                'consulta SELECT nombre as ""Nombre"",cedula as ""Numero de Cédula"",,email as ""Correo Elctrónico"",telefono1 AS ""Numero de Teléfono"",telefono2 as ""Numero de Celular"",direccioncliente as ""Dirección del lugar"" FROM ""DataBase_clientes""
                adaptador.Fill(dt)
            End Using
            dgvclientes.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    'cargar datos en el cotizador jalando datos de los clientes
    Private Sub dgvclientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvclientes.CellDoubleClick
        Try
            If RadioButtonbuscarclientes.Checked = True Then
                frmcotizador.GroupBoxdatoscliente.Show()

                Dim fila As Integer
                fila = dgvclientes.CurrentRow.Index 'agarra el dato de la fila selecionada
                'txtboxagregarmateriales.Text = dgvmateriales.Rows(fila).Cells(0).Value
                frmcotizador.lblnameclient.Text = dgvclientes.Rows(fila).Cells(0).Value
                frmcotizador.lbltipocedula.Text = dgvclientes.Rows(fila).Cells(1).Value
                frmcotizador.lblnumberid.Text = dgvclientes.Rows(fila).Cells(2).Value
                frmcotizador.lblemail.Text = dgvclientes.Rows(fila).Cells(3).Value
                frmcotizador.lblnumbertel.Text = dgvclientes.Rows(fila).Cells(4).Value
                frmcotizador.lblnumbercel.Text = dgvclientes.Rows(fila).Cells(5).Value
                frmcotizador.lbldireccion.Text = dgvclientes.Rows(fila).Cells(6).Value
                frmcotizador.gbdatoscotizador.Show()
                'BringToFront()
                'frmcotizar.GroupBoxdatoscliente.Show()
                Me.Close()
            ElseIf RadioButtonediarseleccion.Checked = True Then
                frmregistrarclientes.borradatosinputs()
                frmregistrarclientes.lblid.Visible = True
                frmregistrarclientes.Show()
                frmregistrarclientes.btnmodificar.Visible = True
                frmregistrarclientes.btnmodificar.Enabled = True
                Dim fila As Integer
                fila = dgvclientes.CurrentRow.Index
                frmregistrarclientes.cmbtipocedula.Text = dgvclientes.Rows(fila).Cells(1).Value
                frmregistrarclientes.txtboxnumerocedula.Text = dgvclientes.Rows(fila).Cells(2).Value
                frmregistrarclientes.txtboxnamecliente.Text = dgvclientes.Rows(fila).Cells(0).Value
                frmregistrarclientes.txtboxcorreoelectronico.Text = dgvclientes.Rows(fila).Cells(3).Value
                frmregistrarclientes.txtboxnumerotel1.Text = dgvclientes.Rows(fila).Cells(5).Value
                frmregistrarclientes.txtboxnumerotel2.Text = dgvclientes.Rows(fila).Cells(4).Value
                frmregistrarclientes.txtboxdireccion.Text = dgvclientes.Rows(fila).Cells(6).Value
            End If


        Catch ex As Exception
            MsgBox("ERROR Clientes sleccion de cliente double click" + ex.ToString)
        End Try
    End Sub
    Sub Marcadorparaborrar(sender As Object, e As DataGridViewCellEventArgs) Handles dgvclientes.CellClick
        If RadioButtonediarseleccion.Checked = True Then
            btnelminar.Enabled = False
        Else
            btnelminar.Enabled = True
        End If

        btnactualizar.Enabled = True
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvclientes.Rows(e.RowIndex)
                lblid.Text = row.Cells("Numero de Cédula").Value.ToString
                lblid2.Text = row.Cells("ID").Value.ToString
                frmregistrarclientes.lblid.Text = row.Cells("ID").Value.ToString


            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub

    Private Sub btn_salir_Click(sender As Object, e As EventArgs) Handles btn_salir.Click
        Dim repuesta As DialogResult
        repuesta = MessageBox.Show("¿Desea salir?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If repuesta = DialogResult.Yes Then
            Close()
        End If
    End Sub
    Private Sub btnelminar_Click(sender As Object, e As EventArgs) Handles btnelminar.Click

        '    DELETE FROM public."DataBase_materiales" 'WHERE <condition>
        'Dim dt As New DataTable
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se borara el registro seleccionado", "Esta seguro que desea eliminar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("DELETE FROM public.db_cotizar_clientes WHERE cedula='" & lblid.Text & "'", con)
                cmd.ExecuteNonQuery()
                CargarDatos()
                con.Close()
                btnelminar.Enabled = False
                btnactualizar.Enabled = True
                MsgBox("Se borro correctamente el cliente")

            End If

        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos" + ex.ToString)

        End Try

    End Sub


    Private Sub btnactualizar_Click(sender As Object, e As EventArgs) Handles btnactualizar.Click
        CargarDatos()
    End Sub

    Private Sub btnagregar_Click(sender As Object, e As EventArgs) Handles btnagregar.Click

        Dim frm = New frmregistrarclientes
        frm.Show()



    End Sub

    Private Sub RadioButtonediarseleccion_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonediarseleccion.CheckedChanged
        btnagregar.Enabled = False
        btnelminar.Enabled = False
    End Sub

    Private Sub RadioButtonbuscarclientes_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonbuscarclientes.CheckedChanged
        btnagregar.Enabled = True
    End Sub
    'buscador De los clientes

    Sub consulta_Dinamica(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT nombre as ""Nombre"",tipocedula as ""Tipo de cédula"",cedula as ""Numero de Cédula"",email as ""Correo Elctrónico"",telefono1 AS ""Numero de Teléfono"",telefono2 as ""Numero de Celular"",direccioncliente as ""Dirección del lugar"" FROM public.db_cotizar_clientes WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR cedula LIKE '" & "%" + buscador + "%" & "' ", con)
            '("Select Clientes.Numero_Cedula as 'ID del Cliente',Placa,Nombre,Clientes.Tiempo_Total'Horas Totales',Tarifa from Clientes where Clientes.Nombre like'" & "%" + buscador + "%" & "' or Clientes.Placa  like'" & "%" + buscador + "%" & "' or Clientes.Numero_Cedula like'" & "%" + buscador + "%" & "'  order by Nombre", con)
            'lblbuscardor por descripcion 
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    Private Sub txtbox_search_TextChanged(sender As Object, e As EventArgs) Handles txtbox_search.TextChanged
        consulta_Dinamica(txtbox_search.Text, dgvclientes)
    End Sub
End Class