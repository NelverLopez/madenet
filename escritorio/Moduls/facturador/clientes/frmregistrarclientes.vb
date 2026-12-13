Imports Npgsql
Public Class frmregistrarclientes
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub registrarclientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ocultardatos()
        If frmclientes.RadioButtonediarseleccion.Checked = True Then
            btnregistar.Visible = False
            btnregistar.Enabled = False
            btnmodificar.Visible = True
            mostardatos()

        Else
            btnmodificar.Visible = False
            btnmodificar.Enabled = False
        End If
    End Sub




    'buscar considencias entre los datos registrados
    Function clienteregistrado(ByVal cedula As String) As Boolean
        Dim resultado As Boolean = False
        Dim dr As NpgsqlDataReader
        Try
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'adaptador = New NpgsqlDataAdapter("SELECT id,nombre as ""Nombre"",cant as ""Cantidad que se utilizara"",""desc"" as ""Descripción del Material""FROM ""DataBase_materiales"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(""desc"") LIKE LOWER('" & "%" + buscador + "%" & "') ", con)

            cmd = New NpgsqlCommand("SELECT cedula FROM public.db_cotizar_clientes WHERE cedula LIKE '" & "%" + cedula + "%" & "' ", con)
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
    'Buscador Declare los clientes

    Private Sub btnregistar_Click(sender As Object, e As EventArgs) Handles btnregistar.Click

        If Me.ValidateChildren And txtboxnamecliente.Text <> String.Empty And txtboxcorreoelectronico.Text <> String.Empty And txtboxdireccion.Text <> String.Empty Then
            If clienteregistrado(txtboxnumerocedula.Text) = False Then
                Dim dt As New DataTable
                Dim repuesta As DialogResult

                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then

                    'Dim cedulanumero As Double
                    'cedulanumero = Val(txtboxnumerocedula.Text)

                    Try
                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO public.db_cotizar_clientes (nombre,tipocedula,cedula,email,telefono1,telefono2,direccioncliente) VALUES (@nombre,@tipocedula,@cedula,@email,@telefono1,@telefono2,@direccioncliente)", con)

                        cmd.Parameters.AddWithValue("@tipocedula", Me.cmbtipocedula.Text)
                        cmd.Parameters.AddWithValue("@cedula", Me.txtboxnumerocedula.Text)
                        cmd.Parameters.AddWithValue("@nombre", Me.txtboxnamecliente.Text)
                        cmd.Parameters.AddWithValue("@email", Me.txtboxcorreoelectronico.Text)
                        If txtboxnumerotel2.Text = String.Empty Then
                            cmd.Parameters.AddWithValue("@telefono1", "0")
                        Else
                            cmd.Parameters.AddWithValue("@telefono1", txtboxnumerotel2.Text)

                        End If
                        cmd.Parameters.AddWithValue("@telefono2", txtboxnumerotel1.Text)
                        cmd.Parameters.AddWithValue("@direccioncliente", Me.txtboxdireccion.Text)

                        cmd.ExecuteNonQuery()
                        MsgBox("Se registro correctamente el cliente")
                        frmclientes.CargarDatos()
                        con.Close()
                        ocultardatos()
                        borradatosinputs()
                        Me.Close()

                    Catch ex As Exception
                        MsgBox("No se pudo conectar a la base de datos" + ex.ToString)
                    End Try
                End If
            Else
                MessageBox.Show("El registro del cliente ya existe", "No se pueden guardar datos iguales", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Else
            MessageBox.Show("No se admiten espacios vacios", "No se pueden dejar espacios Vacidos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Sub mostardatos()
        Label1.Visible = True
        Label3.Visible = True
        Label4.Visible = True
        Label5.Visible = True
        Label6.Visible = True
        Label7.Visible = True
        Label8.Visible = True
        txtboxnumerocedula.Visible = True
        txtboxnamecliente.Visible = True
        txtboxcorreoelectronico.Visible = True
        txtboxnumerotel1.Visible = True
        txtboxnumerotel2.Visible = True
        txtboxdireccion.Visible = True


    End Sub


    Private Sub cmbtipocedula_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbtipocedula.SelectedIndexChanged
        mostardatos()
        If btnmodificar.Visible = True Then
            btnregistar.Visible = False
        Else
            btnregistar.Visible = True
        End If

    End Sub
    Sub ocultardatos()
        'lblidclienteespejo.Visible = False
        Label1.Visible = False
        Label3.Visible = False
        'Label4.Visible = False
        Label5.Visible = False
        Label6.Visible = False
        Label7.Visible = False
        Label8.Visible = False
        txtboxnumerocedula.Visible = False
        txtboxnamecliente.Visible = False
        txtboxcorreoelectronico.Visible = False
        txtboxnumerotel1.Visible = False
        txtboxnumerotel2.Visible = False
        txtboxdireccion.Visible = False
    End Sub
    Sub borradatosinputs()
        txtboxnumerocedula.Clear()
        txtboxnamecliente.Clear()
        txtboxcorreoelectronico.Clear()
        txtboxnumerotel1.Clear()
        txtboxnumerotel2.Clear()
        txtboxdireccion.Clear()
        btnregistar.Visible = False
    End Sub

    'admita solo numeros los texbox
    Private Sub txtboxnumerocedula_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxnumerocedula.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txtboxnumerotel1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxnumerotel1.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub txtboxnumerotel2_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxnumerotel2.KeyPress
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
    'Boton de salir
    Private Sub btn_salir_Click(sender As Object, e As EventArgs) Handles btn_salir.Click
        Dim repuesta As DialogResult
        repuesta = MessageBox.Show("¿Desea salir?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If repuesta = DialogResult.Yes Then
            Close()
            frmclientes.Show()
        End If
    End Sub

    Private Sub btnmodificar_Click(sender As Object, e As EventArgs) Handles btnmodificar.Click
        Dim dt As New DataTable
        Try
            Dim repuesta As DialogResult
            repuesta = MessageBox.Show("Se modificara el registro seleccionado", "Esta seguro que desea modificar ese registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If repuesta = DialogResult.Yes Then
                con = New NpgsqlConnection(cadenaConexion)
                con.Open()
                cmd = New NpgsqlCommand("UPDATE public.db_cotizar_clientes SET tipocedula=@tipocedula,cedula=@cedula,nombre=@nombre,email=@email,telefono1=@telefono1,telefono2=@telefono2,direccioncliente=@direccioncliente WHERE id= " + lblid.Text, con)
                cmd.Parameters.AddWithValue("@tipocedula", Me.cmbtipocedula.Text)
                cmd.Parameters.AddWithValue("@cedula", Me.txtboxnumerocedula.Text)
                cmd.Parameters.AddWithValue("@nombre", Me.txtboxnamecliente.Text)
                cmd.Parameters.AddWithValue("@email", Me.txtboxcorreoelectronico.Text)
                If txtboxnumerotel2.Text = String.Empty Then
                    cmd.Parameters.AddWithValue("@telefono1", "0")
                Else
                    cmd.Parameters.AddWithValue("@telefono1", txtboxnumerotel2.Text)

                End If
                cmd.Parameters.AddWithValue("@telefono2", Me.txtboxnumerotel1.Text)
                cmd.Parameters.AddWithValue("@direccioncliente", Me.txtboxdireccion.Text)

                cmd.ExecuteNonQuery()
                frmclientes.CargarDatos()
                con.Close()

                Me.Close()
                ocultardatos()
                borradatosinputs()

                MessageBox.Show("Se modificaron correctamente los datos", "Se actualizo el cliente adecuadamente", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MsgBox("No se pudo conectar a la base de datos,Update de Modificar cliente porque:" + ex.ToString)
        End Try
    End Sub
End Class