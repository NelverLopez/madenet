Imports Npgsql
Public Class frmcotizar
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmcotizar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        numerodepaquete()
        limpiar()
        txtboxdescuento.Text = 0
        txtboxiva.Text = 13


    End Sub
    Private Sub hora_Tick(sender As Object, e As EventArgs) Handles horayfecha.Tick
        lbldatenow.Text = DateTime.Now.ToShortDateString()
        lblhoranow.Text = DateTime.Now.ToString("hh:mm:ss")
    End Sub

    'Numero Declare cotizacion realizar
    Private Sub numerodepaquete()
        Try
            Dim consulta As String
            Dim ds As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim registro As Double
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'consulta = "Select Factura_Ventas.numero_factura as 'id' From Factura_Ventas order by id desc " '"Select Factura_Ventas.numero_factura as ID from Factura_Ventas order by ID desc limit 1"
            consulta = "SELECT COALESCE(MAX(numerofac), 0) AS ""id"" FROM public.facturacion_facturador"
            sqladaptador = New NpgsqlDataAdapter(consulta, con)
            ds = New DataSet
            sqladaptador.Fill(ds, "Factura")
            registro = ds.Tables("Factura").Rows.Count
            If registro <> 0 Then
                lblnumerocotizador.Text = ds.Tables("Factura").Rows(0).Item("id") + 1
                con.Close()
            Else
                lblnumerocotizador.Text = 1
                con.Close()
            End If
        Catch ex As Exception
            MsgBox("No se pudo cargar el consecutivo id Factura" + ex.ToString)
        End Try
    End Sub

    'fechas 
    Sub fechanow()

    End Sub



    'limpiar cosas y inicios de otras 
    Sub limpiar()
        cmbselecionestadodelacotizacion.SelectedIndex = 0
    End Sub

    Private Sub btnbuscarcliente_Click(sender As Object, e As EventArgs) Handles btnbuscarcliente.Click
        Dim frm = New frmclientes
        frm.Visible = True
        If frm.Visible = True Then
            frm.Visible = False
            frm.Visible = True
        Else
            frm.Show()
        End If
    End Sub


    Private Sub btnagregarlinea_Click(sender As Object, e As EventArgs)
        GroupBoxLineascondesglose.Show()
    End Sub
    'nuemros Para las medidas
    Private Sub txtboxmedidaalto_KeyPress(sender As Object, e As KeyPressEventArgs)
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","
    End Sub



    Private Sub txtboxmedidaancho_KeyPress(sender As Object, e As KeyPressEventArgs)
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub
    Sub calculandosubtotal()
        Dim subtotal As Double
        For Each fila In dgvlineas.Rows
            subtotal += Convert.ToDouble(fila.Cells("Precio").Value)
        Next
        lblsubtotal.Text = subtotal
    End Sub
    'calculando descuento iva y total 
    Sub calculandototal()
        'calcular descuento
        Dim valordescuento, sacardescuento, descuento, subtotal As Double
        valordescuento = Val(txtboxdescuento.Text)
        subtotal = Val(lblsubtotal.Text)
        sacardescuento = valordescuento / 100
        descuento = subtotal * sacardescuento
        lbldescuento.Text = descuento
        'calcular iva 
        Dim valoriva, sacariva, iva As Double
        valoriva = Val(txtboxiva.Text)
        sacariva = valoriva / 100
        iva = subtotal * sacariva
        lblIVA.Text = iva
        'calcular total 
        Dim total1, total2 As Double
        total1 = subtotal - descuento
        total2 = iva + total1
        lbltotal.Text = total2

    End Sub

    'Codigo que vale oro
    'Sub calculandoprecio()

    '    Try
    '        Dim dr As NpgsqlDataReader

    '        con = New NpgsqlConnection(cadenaConexion)
    '        con.Open()
    '        cmd = New NpgsqlCommand("SELECT precio FROM ""DataBase_tipovidrio"" WHERE LOWER(nombre) LIKE LOWER('" + cmbtipovidrio.Text + "')", con)
    '        dr = cmd.ExecuteReader
    '        dr.Read()
    '        lblprecio.Text = dr("precio")


    '        dr.Close()

    '        'Hacer un contador para acumlar la columna de precios para ir sumando

    '        Dim medidaancho, medidaalto, subtotal, preciotipomaterial As Double
    '        Dim cierres As Integer
    '        cierres = Val(txtboxcierres.Text)

    '        preciotipomaterial = Val(lblprecio.Text)
    '        medidaancho = Val(txtboxmedidaancho.Text)
    '        medidaalto = Val(txtboxmedidaalto.Text)
    '        Dim cantidadcalculoancho, cantidadcalculoalto, porcentajeegancia As Double

    '        Dim fila As DataGridViewRow = New DataGridViewRow
    '        Dim alto() As String = {"JAMBA", "LAT.ENGAN", "LAT.CERRAD"}


    '        'sumar += Convert.ToDouble(fila.Cells("Cantidad").Value) * medidaalto 'se calcula precio
    '        frmadmin.conectandodatostxtboxganancia()
    '        porcentajeegancia = Val(frmadmin.txtboxporcentajedeganacia.Text)
    '        For Each fila In dgvlineas.Rows


    '            If fila.Cells("ProductosServicios").Value = "JAMBA" Or fila.Cells("ProductosServicios").Value = "LAT.ENGAN" Or fila.Cells("ProductosServicios").Value = "LAT.CERRAD" Or fila.Cells("ProductosServicios").Value = "ACOPLE" Then
    '                cantidadcalculoalto = Convert.ToDouble(fila.Cells("Cantidad").Value) * medidaalto
    '                fila.Cells("Precio").Value = cantidadcalculoalto * porcentajeegancia / 2 * lblprecio.Text
    '            Else
    '                cantidadcalculoancho = Convert.ToDouble(fila.Cells("Cantidad").Value) * medidaancho
    '                fila.Cells("Precio").Value = cantidadcalculoancho * porcentajeegancia / 2 * lblprecio.Text
    '            End If

    '            If fila.Cells("ProductosServicios").Value = "RODINES" Then

    '                fila.Cells("Cantidad").Value = cierres * 2



    '                fila.Cells("Precio").Value = fila.Cells("Cantidad").Value * 100

    '            End If





    '            subtotal += Convert.ToDouble(fila.Cells("Precio").Value)
    '        Next
    '        lblsubtotal.Text = subtotal



    '        'sacando el total

    '        Dim total, descuentocalculo, ivacalculo, descuento, iva As Double

    '        descuento = Val(txtboxdescuento.Text)
    '        iva = Val(txtboxiva.Text)


    '        If txtboxdescuento.Text <> String.Empty And txtboxiva.Text <> String.Empty Then
    '            descuentocalculo = subtotal * descuento / 100
    '            lbldescuento.Text = descuentocalculo

    '            ivacalculo = subtotal * iva / 100
    '            lblIVA.Text = ivacalculo
    '            total = subtotal + ivacalculo - descuentocalculo
    '            lbltotal.Text = total
    '        ElseIf txtboxiva.Text <> String.Empty And txtboxdescuento.Text = String.Empty Then
    '            ivacalculo = subtotal * iva / 100
    '            lblIVA.Text = ivacalculo
    '            total = subtotal + ivacalculo
    '            lbltotal.Text = total
    '        End If
    '        'igualando IVA y descuento


    '    Catch ex As Exception
    '        MsgBox("No se pudo conectar a la base de datos a la hora de realizar la consulta para hacer el calculo del precio" + ex.ToString)

    '    End Try





    'End Sub


    Private Sub btnreset_Click(sender As Object, e As EventArgs) Handles btnreset.Click



        If dgvlineas.CurrentRow Is Nothing Then
            MessageBox.Show("No hay más filas que eliminar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)


        Else
            Dim FilaSeleccionada As Integer = dgvlineas.CurrentRow.Index
            If dgvlineas.Rows.Count > 0 Then
                dgvlineas.Rows.Remove(dgvlineas.Rows(FilaSeleccionada))

            Else
                   MessageBox.Show("No hay más filas que eliminar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If


        End If

    End Sub



    Private Sub txtboxdescuento_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxdescuento.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub

    Private Sub txtboxiva_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtboxiva.KeyPress
        e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar) And Not e.KeyChar.ToString() = ","

    End Sub

    Private Sub btnrealizarcotizacion_Click(sender As Object, e As EventArgs) Handles btnrealizarcotizacion.Click
        frmagregar.Show()
        If frmagregar.Visible = True Then
            frmagregar.Visible = False
            frmagregar.Visible = True
        End If
    End Sub

    Private Sub ButtonCalcular_Click(sender As Object, e As EventArgs) Handles ButtonCalcular.Click
        calculandosubtotal()
        calculandototal()

    End Sub
    Private Sub AbrirFormHija(ByVal formhija As Object)
        If frmdasprincipal.panelcontenedor.Controls.Count > 0 Then frmdasprincipal.Controls.RemoveAt(0)
        Dim fh As Form = formhija

        fh.TopLevel = False
        fh.Dock = DockStyle.Fill

        dashboardfacturador.Controls.Add(fh)
        dashboardfacturador.Tag = fh
        fh.Show()
    End Sub
    Private Sub btnfacturar_Click(sender As Object, e As EventArgs) Handles btnfacturar.Click
        calculandosubtotal()
        calculandototal()
        Dim urldefactura, reportenumero As String
        Dim reprotenumero As Integer
        reprotenumero = lblnumerocotizador.Text
        reportenumero = Val(reprotenumero)
        urldefactura = dominio + factura + reportenumero + uplus



        '##############################################################################################################
        If dgvlineas.Rows.Count > 0 Then
            Dim dt As New DataTable
            Dim repuesta As DialogResult

            repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If repuesta = DialogResult.Yes Then
                Try
                    con = New NpgsqlConnection(cadenaConexion)
                    con.Open()
                    cmd = New NpgsqlCommand("INSERT INTO public.facturacion_facturador(nombrecliente, cedulacliente, tipocedula, correocliente, telefono1, telefono2, direccion, numerofac, fecha, productos, cant, precioc, subtotal, descuentodigi, ivadigi, descuento,metodopago, iva, total) VALUES (@nombrecliente, @cedulacliente, @tipocedula, @correocliente, @telefono1, @telefono2, @direccion, @numerofac, @fecha, @productos, @cant, @precioc, @subtotal, @descuentodigi, @ivadigi, @descuento,@metodopago,@iva, @total)", con)

                    For Each fila In dgvlineas.Rows
                        cmd.Parameters.Clear()
                        cmd.Parameters.AddWithValue("@productos", Convert.ToString(fila.Cells("ProductosServicios").Value))
                        cmd.Parameters.AddWithValue("@cant", Convert.ToDouble(fila.Cells("Cantidad").Value))
                        cmd.Parameters.AddWithValue("@precioc", Convert.ToDouble(fila.Cells("Precio").Value))
                        cmd.Parameters.AddWithValue("@nombrecliente", lblnameclient.Text)
                        cmd.Parameters.AddWithValue("@cedulacliente", Convert.ToInt32(lblnumberid.Text))
                        cmd.Parameters.AddWithValue("@tipocedula", lbltipocedula.Text)
                        cmd.Parameters.AddWithValue("@correocliente", lblemail.Text)
                        cmd.Parameters.AddWithValue("@telefono1", Convert.ToInt32(lblnumbercel.Text))
                        cmd.Parameters.AddWithValue("@telefono2", Convert.ToInt32(lblnumbertel.Text))
                        cmd.Parameters.AddWithValue("@direccion", lbldireccion.Text)
                        cmd.Parameters.AddWithValue("@numerofac", Convert.ToInt32(lblnumerocotizador.Text))
                        cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(lbldatenow.Text))
                        cmd.Parameters.AddWithValue("@subtotal", Convert.ToDouble(lblsubtotal.Text))
                        cmd.Parameters.AddWithValue("@descuentodigi", Convert.ToDouble(txtboxdescuento.Text))
                        cmd.Parameters.AddWithValue("@ivadigi", Convert.ToDouble(txtboxiva.Text))
                        cmd.Parameters.AddWithValue("@descuento", Convert.ToDouble(lbldescuento.Text))
                        cmd.Parameters.AddWithValue("@metodopago", cmbselecionestadodelacotizacion.Text)
                        cmd.Parameters.AddWithValue("@iva", Convert.ToDouble(lblIVA.Text))
                        cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lbltotal.Text))

                        cmd.ExecuteNonQuery()

                    Next

                    con.Close()
                    MsgBox("Se realizo la factura")
                    Dim respuesta As DialogResult
                    respuesta = MessageBox.Show("La factura se genero en el siguiente enlace" + urldefactura, "Deseas abrir la factura?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If respuesta = DialogResult.Yes Then
                        System.Diagnostics.Process.Start(urldefactura)

                    End If

                Catch ex As Exception
                    MsgBox("No se pudo conectar a la base de datos a la hota de conectar los datos de la factura" + ex.ToString)
                End Try
            End If

        Else
            MessageBox.Show("No se admiten espacios vacios", "No se pueden dejar espacios Vacidos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        Me.Close()
        Dim frm As New frmcotizar
        If Me.Visible = False Then




        Else
            Me.Visible = False
            frm.ShowDialog()

        End If




    End Sub

    Private Sub txtboxdescuento_TextChanged(sender As Object, e As EventArgs) Handles txtboxdescuento.TextChanged

    End Sub
End Class