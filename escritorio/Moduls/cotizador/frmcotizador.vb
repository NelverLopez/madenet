Imports System.Security.Cryptography
Imports Npgsql

Public Class frmcotizador
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
        lbldatenow.Visible = False   ' etiqueta de pruebas del código original
    End Sub

    ' Ordena la pantalla en filas: barra de acciones, cliente y datos, ventana, paquete y desglose.
    Private Sub OrdenarPantalla()
        Dim m As Integer = CInt(16 * Me.DeviceDpi / 96)
        btnbuscarcliente.Location = New Point(m, m)
        btnnuevacotizacion.Size = New Size(btnnuevacotizacion.Width, btnbuscarcliente.Height)
        btnnuevacotizacion.Location = New Point(btnbuscarcliente.Right + m \ 2, m)

        Dim fila1 As Integer = btnbuscarcliente.Bottom + m
        GroupBoxdatoscliente.Location = New Point(m, fila1)
        GroupBoxTiempo.Location = New Point(GroupBoxdatoscliente.Right + m, fila1)

        Dim fila2 As Integer = Math.Max(GroupBoxdatoscliente.Bottom, GroupBoxTiempo.Bottom) + m
        gbdatoscotizador.Location = New Point(m, fila2)
        btnrealizarcotizacion.Location = New Point(gbdatoscotizador.Right + m,
                                                   gbdatoscotizador.Top + (gbdatoscotizador.Height - btnrealizarcotizacion.Height) \ 2)
        PictureBoxlinea.Image = Nothing
        PictureBoxlinea.Size = New Size(0, 0)

        Dim fila3 As Integer = gbdatoscotizador.Bottom + m
        gbcreandopaquete.Location = New Point(m, fila3)
        gbdesgloce.Location = New Point(gbcreandopaquete.Right + m, fila3)
    End Sub

    Private Sub frmcotizador_Shown(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Me.Visible Then OrdenarPantalla()
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmcotizador_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        llenarComboBoxventana(ComboBoxtipoventana)
        conenctandoaseleciondeligue()
        conenctandoacmbcolor()
        numerodepaquete()
        txtboxdescuento.Text = 0
        txtboxiva.Text = 13
        ComboBoxUtilidad.Text = "0"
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
    Private Sub hora_Tick(sender As Object, e As EventArgs) Handles horayfecha.Tick
        lblfechanow.Text = DateTime.Now.ToShortDateString()
        lblhoranow.Text = DateTime.Now.ToString("hh:mm:ss")
    End Sub
    Private Sub btnbuscarcliente_Click(sender As Object, e As EventArgs) Handles btnbuscarcliente.Click
        frmclientes2.ShowDialog()
        cargarutilidad()
    End Sub

    Private Sub txtboxanch_TextChanged(sender As Object, e As EventArgs) Handles txtboxanch.TextChanged
        btnrealizarcotizacion.Show()
        btncotizacion.Visible = True

    End Sub
    Sub llenarComboBoxventana(ByVal cb As ComboBox)
        Try

            Dim ds1 As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Dim consultapaquete As String
            consultapaquete = "SELECT modificacion AS ""Ventana"" FROM ""DataBase_configuracion"" WHERE nombre='" & frmsettingscotizador.lblnombrepaquete.Text & "'"

            con = New NpgsqlConnection(cadenaConexion)
            sqladaptador = New NpgsqlDataAdapter(consultapaquete, con)
            ds1 = New DataSet
            sqladaptador.Fill(ds1, "Ventana")
            ComboBoxtipoventana.DataSource = ds1.Tables(0)
            ComboBoxtipoventana.DisplayMember = "Ventana"
            ComboBoxtipoventana.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS while llenar combo box ventanas..." + ex.Message)

        End Try

    End Sub
    Sub conenctandoaseleciondeligue()
        Try

            Dim ds1 As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter

            Dim consultapaquete As String
            consultapaquete = "SELECT modificacion FROM ""DataBase_configuracion"" WHERE nombre='" & frmMateriales.lblcategoria.Text & "'"

            con = New NpgsqlConnection(cadenaConexion)
            sqladaptador = New NpgsqlDataAdapter(consultapaquete, con)
            ds1 = New DataSet
            sqladaptador.Fill(ds1, "modificacion")
            ComboBoxcategoria.DataSource = ds1.Tables(0)
            ComboBoxcategoria.DisplayMember = "modificacion"
            ComboBoxcategoria.SelectedIndex = -1


        Catch ex As Exception
            MsgBox("No se pudo cargar los datos del combo box al paquete" + ex.ToString)

        End Try
    End Sub
    Sub conenctandoacmbcolor()
        Try

            Dim ds1 As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim consultapaquete As String
            consultapaquete = "SELECT modificacion FROM ""DataBase_configuracion"" WHERE nombre='" & frmMateriales.lblcolor.Text & "'"
            con = New NpgsqlConnection(cadenaConexion)
            sqladaptador = New NpgsqlDataAdapter(consultapaquete, con)
            ds1 = New DataSet
            sqladaptador.Fill(ds1, "modificacion")
            ComboBoxColor.DataSource = ds1.Tables(0)
            ComboBoxColor.DisplayMember = "modificacion"
            ComboBoxColor.SelectedIndex = -1

        Catch ex As Exception
            MsgBox("No se pudo cargar los datos del combo box al paquete" + ex.ToString)

        End Try
    End Sub
    Private Sub numerodepaquete()
        Try
            Dim consulta As String
            Dim ds As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim registro As Double
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            consulta = "SELECT COALESCE(MAX(numerocotizacion), 0) AS ""id"" FROM db_cotizar_cotizacion" '"Select Factura_Ventas.numero_factura as ID from Factura_Ventas order by ID desc limit 1"
            'consulta = "SELECT  numerofac as ""id"" FROM public.facturacion_facturador order by id desc"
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
    Function agregarcodigo(ByVal codigo As Integer) As String
        Try
            Dim valorcodigo, valorcmbcolor, agregar, agregar2, buscarcaracter, encontrado As String
            buscarcaracter = "-"
            If ComboBoxColor.Text <> String.Empty Then
                valorcodigo = codigo
                valorcmbcolor = ComboBoxColor.Text
                encontrado = InStr(1, valorcmbcolor, buscarcaracter)
                If encontrado <> 0 Then
                    agregar = valorcodigo & "-" & valorcmbcolor.Substring(0, 2) & valorcmbcolor.Substring(encontrado, 2)


                End If
            End If

        Catch ex As Exception
            MessageBox.Show("Color - hay error a la hora de asignarle", "Nw", MessageBoxButtons.OK)

        End Try



    End Function
    Function CargarDatosaccesorios(ByVal excepcion As String) As String
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()

            Using adaptador As New NpgsqlDataAdapter("SELECT codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",precio AS ""Precio"" FROM ""DataBase_accesorios"" WHERE ligue='" + ComboBoxcategoria.Text + "'AND LOWER(nombre)  NOT LIKE LOWER('" + excepcion + "%')  ", con)
                'Fecha, Fecha_Salida, Hora_Entrada, Hora_Salida, Tiempo_Total, Tarifa
                adaptador.Fill(dt)
            End Using
            dgvaccesorios.DataSource = dt

            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS de accesoriosv " + ex.Message)
        End Try
    End Function
    Function CargarDatosaluminio(ByVal excepcion As String) As String
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()

            Using adaptador As New NpgsqlDataAdapter("SELECT codigo AS ""Código"",nombre as ""Nombre"",color AS""Color"",precio AS ""Precio""FROM ""DataBase_materiales"" WHERE ligue='" + ComboBoxcategoria.Text + "'AND LOWER(nombre)  NOT LIKE LOWER('" + excepcion + "%') AND color='" & ComboBoxColor.Text & "'", con)
                'Fecha, Fecha_Salida, Hora_Entrada, Hora_Salida, Tiempo_Total, Tarifa
                adaptador.Fill(dt)
            End Using
            dgvMateriales.DataSource = dt

            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS dentro la consulta funcion..." + ex.Message)
        End Try
    End Function

    Private Sub btnrealizarcotizacion_Click(sender As Object, e As EventArgs) Handles btnrealizarcotizacion.Click
        PictureBoxlinea.Show()
        gbdesgloce.Show()

        Dim cmbventana As String = ComboBoxtipoventana.Text
        Dim cmbcategoria As String = ComboBoxcategoria.Text
        Dim cantidad, totalmedida, total, ancho, alto As Double
        alto = Val(txtboxalt.Text)
        ancho = Val(txtboxanch.Text)
        Dim valorcmbcolor As String
        valorcmbcolor = ComboBoxColor.Text
        Dim cierres As Double
        'If lbldatenow.Text = "Funciona"  gbcreandopaquete.Show() Then

        'End If
        cierres = Val(txtboxcierres.Text)
        If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If cmbventana = "VENTANA EN 2 PAÑOS" Then
                    ' lbldatenow.Text = "Funciona"
                    gbcreandopaquete.Show()
                    CargarDatosaluminio("Adapta")
                    CargarDatosaccesorios("n")

                    txtboxcedazo.Enabled = False
                    txtboxcurva.Enabled = False
                    'agregar las cantidades
                    'ventana de dos paños L50
                    Dim fila As DataGridViewRow = New DataGridViewRow
                    Dim buscarcaracter, encontrado As String

                    buscarcaracter = "-"
                    encontrado = InStr(1, valorcmbcolor, buscarcaracter)
                    'Label11.Text = "741593" & "-" & valorcmbcolor.Substring(0, 2)
                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741593" & "-" & valorcmbcolor.Substring(0, 2) Then
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741588" & "-" & valorcmbcolor.Substring(0, 2) Then
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741592" & "-" & valorcmbcolor.Substring(0, 2) Then
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741589" & "-" & valorcmbcolor.Substring(0, 2) Then
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741594" & "-" & valorcmbcolor.Substring(0, 2) Then
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741591" & "-" & valorcmbcolor.Substring(0, 2) Then

                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741590" & "-" & valorcmbcolor.Substring(0, 2) Then

                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If

                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "813105" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813105-Si" Then 'Rodin plastico

                            cantidadacce = cierres * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811801" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811801-Si" Then '*Cierre p/L50 Media Luna
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text)
                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "812402" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812402-Si" Or fila.Cells("Código").Value = "812402-GR" Then 'Felpa Puerta Delgada Gris p/5525
                            cantidadacce = alto * 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10

                            cantidadacce = alto * 4 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 24
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 12
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next


                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If
            '######################################################################################################################################################################
            'Ventana en 3 pa;os fijo al centro L50
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If ComboBoxtipoventana.Text = "VENTANA EN 3 PAÑOS FIJO AL CENTRO" Then
                    CargarDatosaluminio("s")
                    CargarDatosaccesorios("n")
                    gbcreandopaquete.Show()
                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741593" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741588" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741592" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741589" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741594" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)

                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741591" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical)

                            cantidad = 3
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741590" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)
                            cantidad = 3
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741597" & "-" & valorcmbcolor.Substring(0, 2) Then 'Acople / Adaptador *******************
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If

                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "813105" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813105-Si" Then 'Rodin plastico
                            cantidadacce = cierres * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811801" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811801-Si" Then '*Cierre p/L50 Media Luna
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text)
                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "812402" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812402-Si" Or fila.Cells("Código").Value = "812402-GR" Then 'Felpa Puerta Delgada Gris p/5525
                            cantidadacce = alto * 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10

                            cantidadacce = alto * 4 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 30
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 8
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 15
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next





                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If
            '######################################################################################################################################################################
            '        VENTANA EN 4 PAÑOS CORREDIZA 5080
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If buscadorpalabrasventanas(cmbventana, "v") = True And buscadorpalabrasventanas(cmbventana, "4") = True And buscadorpalabrasventanas(cmbventana, "P") = True Then
                    CargarDatosaluminio("s")
                    CargarDatosaccesorios("n")
                    gbcreandopaquete.Show()

                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741593" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741588" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741592" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741589" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741594" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)

                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741591" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical)

                            cantidad = 4
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741590" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)
                            cantidad = 4
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741597" & "-" & valorcmbcolor.Substring(0, 2) Then 'Acople / Adaptador *******************
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If

                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "813105" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813105-Si" Then 'Rodin plastico
                            cantidadacce = cierres * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811801" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811801-Si" Then '*Cierre p/L50 Media Luna
                            txtboxcierres.Text = 2
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text)

                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "812402" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812402-Si" Or fila.Cells("Código").Value = "812402-GR" Then 'Felpa Puerta Delgada Gris p/5525
                            cantidadacce = alto * 6
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10

                            cantidadacce = alto * 8 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 30
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 8
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 15
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next


                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If
            '######################################################################################################################################################################
            '        VENTANA EN 2 PAÑOS CURVA L50
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If buscadorpalabrasventanas(cmbventana, "v") = True And buscadorpalabrasventanas(cmbventana, "2") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "C") = True And buscadorpalabrasventanas(cmbcategoria, "L50") = True Then
                    CargarDatosaluminio("Adapta")
                    CargarDatosaccesorios("n")

                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741593" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741588" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741592" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741589" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741594" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)

                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741591" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical)

                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741590" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If


                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "813105" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813105-Si" Then 'Rodin plastico
                            cantidadacce = cierres * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811801" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811801-Si" Then '*Cierre p/L50 Media Luna
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text)

                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "812402" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812402-Si" Or fila.Cells("Código").Value = "812402-GR" Then 'Felpa Puerta Delgada Gris p/5525
                            cantidadacce = alto * 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10

                            cantidadacce = alto * 4 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 24
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 12
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next




                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If
            '######################################################################################################################################################################
            'L80 PUERTA P-80 2 PAÑOS
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If cmbventana = "PUERTA P-80 2 PAÑOS" Then
                    ' lbldatenow.Text = "Funciona"
                    CargarDatosaluminio("Adaptador")
                    CargarDatosaccesorios("n")
                    gbcreandopaquete.Show()
                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741581" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)1
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741582" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)2
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741586" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)3
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741595" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)4
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741583" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)5

                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741585" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical) LAT.CERRAD

                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741584" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)LAT.ENGAN
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741596" & "-" & valorcmbcolor.Substring(0, 2) Then 'Pisa Alfombra
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If


                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "813106" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813106-Si" Then '*Rodin Rodin Plastico p/L80 
                            cantidadacce = 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811703" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811703-Si" Or fila.Cells("Código").Value = "811703-Na" Then 'Llavin CERRADURA L80 CON LLAVE Y HALADERA NATURAL
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text)

                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If

                        If fila.Cells("Código").Value = "812403" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812403-Si" Or fila.Cells("Código").Value = "812403-GR" Then '*FelpaFELPA PUERTA DELGADA GRIS
                            cantidadacce = alto * 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10
                            cantidadacce = alto * 4 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 24
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 8
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 12
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next


                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If

            '######################################################################################################################################################################
            '        PUERTA P-80 4 PAÑOS 
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "2") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "C") = True And buscadorpalabrasventanas(cmbcategoria, "80") = True Then
                    CargarDatosaluminio("w")
                    CargarDatosaccesorios("n")

                    ' lbldatenow.Text = "Funciona"
                    gbcreandopaquete.Show()
                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741581" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)1
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741582" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)2
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741586" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)3
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741595" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)4
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741583" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)5

                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741585" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical) LAT.CERRAD

                            cantidad = 4
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741584" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)LAT.ENGAN
                            cantidad = 4
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741596" & "-" & valorcmbcolor.Substring(0, 2) Then 'Pisa Alfombra
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741580" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "741580-Na" Then 'Acople/Adaptador
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = alto * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If


                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "811703" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811703-Si" Or fila.Cells("Código").Value = "811703-Na" Then 'Llavin CERRADURA L80 CON LLAVE Y HALADERA NATURAL
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text)

                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "813106" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813106-Si" Then '*Rodin Rodin Plastico p/L80 
                            cantidadacce = Val(txtboxcierres.Text) * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                        If fila.Cells("Código").Value = "812403" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812403-Si" Or fila.Cells("Código").Value = "812403-GR" Then '*FelpaFELPA PUERTA DELGADA GRIS
                            cantidadacce = alto * 6
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10
                            cantidadacce = alto * 8 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 40
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 20
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 15
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next


                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If
            '######################################################################################################################################################################
            '        PUERTA P-80 2 PAÑOS CEDAZO
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "2") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "C") = True And buscadorpalabrasventanas(cmbcategoria, "80") = True Then
                    CargarDatosaluminio("adap")
                    CargarDatosaccesorios("n")

                    ' lbldatenow.Text = "Funciona"
                    gbcreandopaquete.Show()
                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741581" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)1
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741582" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)2
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741586" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)3
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741595" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)4
                            cantidad = 1.5
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741583" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)5

                            cantidad = 1.5
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741585" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical) LAT.CERRAD

                            cantidad = 3
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741584" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)LAT.ENGAN
                            cantidad = 3
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741596" & "-" & valorcmbcolor.Substring(0, 2) Then 'Pisa Alfombra
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "740022" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "741580-Si" Then 'Moldura
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = alto * 2 + ancho
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If



                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "811703" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811703-Si" Or fila.Cells("Código").Value = "811703-Na" Then 'Llavin CERRADURA L80 CON LLAVE Y HALADERA NATURAL
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = Val(txtboxcierres.Text) + 1

                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "813106" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813106-Si" Then '*Rodin Rodin Plastico p/L80 

                            cantidadacce = Val(txtboxcierres.Text) * 2 + 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811702" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811702-Ne" Then 'Cierres
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = alto * 6
                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce
                            Else
                                MessageBox.Show("Este paquete debe contener cierres/Lavines,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            End If

                        End If
                        If fila.Cells("Código").Value = "812403" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812403-Si" Or fila.Cells("Código").Value = "812403-GR" Then '*FelpaFELPA PUERTA DELGADA GRIS
                            cantidadacce = alto * 6
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10
                            cantidadacce = alto * 10 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 40
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 20
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 15
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next

                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else


            End If
            '######################################################################################################################################################################
            '        PUERTA CORREDIZA P-80 4 PAÑOS CON CEDAZO
            If cmbventana <> String.Empty And ComboBoxcategoria.Text <> String.Empty And ComboBoxColor.Text <> String.Empty And txtboxalt.Text <> String.Empty And txtboxanch.Text <> String.Empty Then
                If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "4") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "C") = True And buscadorpalabrasventanas(cmbcategoria, "80") = True Then
                    CargarDatosaluminio("x")
                    CargarDatosaccesorios("n")

                    ' lbldatenow.Text = "Funciona"
                    gbcreandopaquete.Show()
                    'Aluminio
                    For Each fila In dgvMateriales.Rows
                        If fila.Cells("Código").Value = "741581" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Superior Hoja (Cargador)1
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total

                        End If
                        If fila.Cells("Código").Value = "741582" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Inferior Hoja (Umbral)2
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741586" & "-" & valorcmbcolor.Substring(0, 2) Then 'Contramarco Lateral (Jamba)3
                            cantidad = 2
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741595" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Inferior Hoja (Inferior Hoja)4
                            cantidad = 1.5
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741583" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Superior Hoja (Superior Hoja)5

                            cantidad = 1.5
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad

                        End If
                        If fila.Cells("Código").Value = "741585" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical (Vertical) LAT.CERRAD

                            cantidad = 6
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741584" & "-" & valorcmbcolor.Substring(0, 2) Then 'Marco Vertical Centro (Vertical Centro)LAT.ENGAN
                            cantidad = 6
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = 2.3 * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741596" & "-" & valorcmbcolor.Substring(0, 2) Then 'Pisa Alfombra
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = ancho * cantidad
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If
                        If fila.Cells("Código").Value = "741580" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "741580-Si" Then 'Acople/Adaptador
                            cantidad = 1
                            fila.Cells("cantidad").Value = cantidad
                            totalmedida = alto * 2 + ancho
                            total = totalmedida * fila.Cells("Precio").Value
                            fila.Cells("Total").Value = total
                            fila.Cells("cantidad").Value = cantidad
                        End If



                    Next
                    'Accesorios
                    For Each fila In dgvaccesorios.Rows
                        Dim totalacce, cantidadacce As Double
                        If fila.Cells("Código").Value = "811703" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811703-Si" Or fila.Cells("Código").Value = "811703-Na" Then 'Llavin CERRADURA L80 CON LLAVE Y HALADERA NATURAL
                            If txtboxcierres.Text <> String.Empty Then 'llavin
                                cantidadacce = Val(txtboxcierres.Text) + 2

                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce

                            Else
                                MessageBox.Show("Este paquete debe contener cierres,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            End If

                        End If
                        If fila.Cells("Código").Value = "813106" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "813106-Si" Then '*Rodin Rodin Plastico p/L80 

                            cantidadacce = 4
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811603" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811603-Si" Then 'Cedazo
                            If txtboxcierres.Text <> String.Empty Then
                                cantidadacce = alto * 2
                                fila.Cells("cantidadaccesorios").Value = cantidadacce
                                totalacce = fila.Cells("Precio").Value * cantidadacce
                                fila.Cells("totalacce").Value = totalacce
                            Else
                                MessageBox.Show("Este paquete debe contener cierres/Lavines,ingrese un valor no puede ir vacido", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)

                            End If

                        End If
                        If fila.Cells("Código").Value = "812403" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812403-Si" Or fila.Cells("Código").Value = "812403-GR" Then '*Felpa FELPA PUERTA DELGADA GRIS
                            cantidadacce = alto * 6
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                        If fila.Cells("Código").Value = "812203" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "812203-Si" Then '*************Empaque  Presion 10
                            cantidadacce = alto * 10 + ancho * 2
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811001" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811001-Si" Then '****************** Tornillo 
                            cantidadacce = 40
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811004" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811004-Si" Then '**************** Guias
                            cantidadacce = 20
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If
                        If fila.Cells("Código").Value = "811002" & "-" & valorcmbcolor.Substring(0, 2) Or fila.Cells("Código").Value = "811002-Si" Then '**************** Spander
                            cantidadacce = 15
                            fila.Cells("cantidadaccesorios").Value = cantidadacce
                            totalacce = fila.Cells("Precio").Value * cantidadacce
                            fila.Cells("totalacce").Value = totalacce
                        End If

                    Next
                Else
                    ' lbldatenow.Text = "No funciona"
                End If
            Else
            End If
        Else
            MessageBox.Show("Se encontraron datos vacidos", "Aviso", MessageBoxButtons.OK)
        End If

    End Sub
    Function buscadorpalabrasventanas(ByVal buscador As String, ByVal clave As String) As Boolean
        Dim upperCasebuscar As String = buscador
        Dim lowerCasebuscar As String = LCase(upperCasebuscar)
        Dim upperCaseclave As String = clave
        Dim lowerCaseclave As String = LCase(upperCaseclave)
        Dim resultado As Boolean = False

        Dim n As Integer = 0
        For Each c As Char In lowerCasebuscar
            If c = lowerCaseclave Then
                n += 1
                resultado = True


            End If

        Next


        Return resultado
    End Function
    Function buscadorpalabrasventanas2(ByVal buscador As String, ByVal clave As String) As Boolean
        Dim upperCasebuscar As String = buscador
        Dim lowerCasebuscar As String = LCase(upperCasebuscar)
        Dim upperCaseclave As String = clave
        Dim lowerCaseclave As String = LCase(upperCaseclave)
        Dim resultado As Boolean = False

        Dim n As Integer = 0
        For Each c As Char In lowerCasebuscar
            If c = lowerCaseclave Then
                n += 1
                resultado = True


            End If

        Next


        Return resultado
    End Function
    Private Sub ComboBoxColor_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxColor.SelectedIndexChanged
        Dim cmbventana As String = ComboBoxtipoventana.Text
        Dim cmbcategoria As String = ComboBoxcategoria.Text

        If buscadorpalabrasventanas(cmbventana, "v") = True And buscadorpalabrasventanas(cmbventana, "2") = True And buscadorpalabrasventanas(cmbventana, "p") = True Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = False
            lblidentificaionpaquete.Text = "Ventana 2 Paños Estado:OK L50"
            Label11.Text = "Cierres:"

        End If
        If ComboBoxtipoventana.Text = "VENTANA EN 3 PAÑOS FIJO AL CENTRO" Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = False
            lblidentificaionpaquete.Text = "Ventan 3 Paños FC Estado:OK L50"
            Label11.Text = "Cierres:"
        ElseIf buscadorpalabrasventanas(cmbventana, "V") = True And buscadorpalabrasventanas(cmbventana, "3") = True Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = True
            lblidentificaionpaquete.Text = "Ventana 3 Paños CC Estado:OK L50"
            Label11.Text = "Cierres:"

        End If

        'End If
        If buscadorpalabrasventanas(cmbventana, "v") = True And buscadorpalabrasventanas(cmbventana, "4") = True And buscadorpalabrasventanas(cmbventana, "P") = True And cmbcategoria = "ALUMINIO L50" Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = False
            Label11.Text = "Cierres:"
            lblidentificaionpaquete.Text = "Ventana 4 Paños C Estado:OK L50"
        End If


        'If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "P") = True Then
        If cmbventana = "PUERTA P-80 2 PAÑOS" Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = False
            Label11.Text = "Llavin:"
            lblidentificaionpaquete.Text = "Puerta 2 Paños L80 Estado:OK"
        End If
        If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "4") = True And cmbcategoria = "ALUMINIO L80" Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = False
            Label11.Text = "Llavin:"
            lblidentificaionpaquete.Text = "Ventana 4 Paños C Estado:OK 8020"
        End If
        If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "4") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbcategoria, "80") = True Then
            txtboxcedazo.Enabled = False
            txtboxcurva.Enabled = False
            Label11.Text = "Llavin:"
        End If
        If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "2") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "C") = True And buscadorpalabrasventanas(cmbcategoria, "80") = True Then
            txtboxcedazo.Enabled = True
            txtboxcurva.Enabled = False
            Label11.Text = "Llavin:"
        End If
        If buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "4") = True And buscadorpalabrasventanas(cmbventana, "P") = True And buscadorpalabrasventanas(cmbventana, "C") = True And buscadorpalabrasventanas(cmbcategoria, "80") = True Then
            Label11.Text = "Llavin:"
            txtboxcedazo.Enabled = True
            txtboxcurva.Enabled = False
        End If



    End Sub

    Private Sub btnbuscarvidrios_Click(sender As Object, e As EventArgs) Handles btnbuscarvidrios.Click
        If frmbuscarvidrio.Visible = True Then
            frmbuscarvidrio.Close()
        Else
            frmbuscarvidrio.ShowDialog()
        End If
    End Sub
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

    Private Sub btnnuevacotizacion_Click(sender As Object, e As EventArgs) Handles btnnuevacotizacion.Click
        ocultar()

    End Sub

    Sub ocultar()
        gbcreandopaquete.Visible = False
        GroupBoxdatoscliente.Visible = False
        gbdatoscotizador.Visible = False
        numerodepaquete()
        lbldireccion.ResetText()
        lblemail.ResetText()
        lblnameclient.ResetText()
        lbltipocedula.ResetText()
        lblnumbercel.ResetText()
        lblnumbertel.ResetText()
        lblnumberid.ResetText()
        lblsubtotalaccesorios.ResetText()
        lblsubtotalaluminio.ResetText()
        lblsubtotalvidrios.ResetText()
        conenctandoaseleciondeligue()
        conenctandoacmbcolor()
        PictureBoxlinea.Hide()
        btnrealizarcotizacion.Visible = False
        ComboBoxcategoria.ResetText()
        ComboBoxColor.ResetText()
        ComboBoxtipoventana.ResetText()
        txtboxalt.ResetText()
        txtboxanch.ResetText()
        txtboxcedazo.ResetText()
        txtboxcierres.ResetText()
        txtboxcurva.ResetText()
        btncotizacion.Visible = False
        gbdesgloce.Visible = False
        txtboxdescuento.Text = 0
        txtboxiva.Text = 13
        ComboBoxUtilidad.Text = "0"



    End Sub
    Sub subtotalesdatagrid()
        Dim subtotalacce, subtotalvidrio, subtotalaluminio, porcentajeutilidad, utilidad, sacarutilidad As Double

        utilidad = Val(ComboBoxUtilidad.Text)
        porcentajeutilidad = utilidad / 100

        If vidriosdgv.Rows.Count <> 0 Then
            For Each fila In dgvMateriales.Rows
                subtotalaluminio += Convert.ToDouble(fila.Cells("Total").Value)
            Next
            lblsubtotalaluminio.Text = subtotalaluminio

            For Each fila In dgvaccesorios.Rows
                subtotalacce += Convert.ToDouble(fila.Cells("totalacce").Value)
            Next
            lblsubtotalaccesorios.Text = subtotalacce

            For Each fila In vidriosdgv.Rows
                subtotalvidrio += Convert.ToDouble(fila.Cells("totalvidrio").Value)
            Next
            lblsubtotalvidrios.Text = subtotalvidrio

            Dim subtotalfinal, total, descuento, iva, porcentajedescuento, porcentajeiva, sacardescuento, sacariva, total1, total2 As Double

            subtotalfinal = subtotalaluminio + subtotalvidrio + subtotalacce

            descuento = Val(txtboxdescuento.Text)
            iva = Val(txtboxiva.Text)
            porcentajedescuento = descuento / 100
            sacardescuento = subtotalfinal * porcentajedescuento
            porcentajeiva = iva / 100
            sacariva = porcentajeiva * subtotalfinal
            sacarutilidad = subtotalfinal * porcentajeutilidad
            total = subtotalfinal + sacarutilidad + sacariva - sacardescuento
            'total2 = total1 
            'total = total2

            lblIVA.Text = sacariva
            lbldescuento.Text = sacardescuento
            lblsubtotalfinal.Text = subtotalfinal
            lbltotal.Text = total



        Else
            MessageBox.Show("Se encontraron datos vacidos", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btncotizacion_Click(sender As Object, e As EventArgs) Handles btncotizacion.Click
        subtotalesdatagrid()

        Dim dt As New DataTable
            Dim repuesta As DialogResult

            repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If repuesta = DialogResult.Yes Then
            Try
                '    Dim urldefactura, reportenumero As String
                '    Dim reprotenumero As Integer
                '    reprotenumero = lblnumerocotizador.Text
                '    reportenumero = Val(reprotenumero)
                '    urldefactura = dominio + factura + reportenumero + uplus

                If dgvaccesorios.Rows.Count > 0 And dgvMateriales.Rows.Count > 0 And vidriosdgv.Rows.Count > 0 Then

                    con = New NpgsqlConnection(cadenaConexion)
                    con.Open()
                    cmd = New NpgsqlCommand("INSERT INTO public.db_cotizar_cotizacion(ids,nombrecliente,email,tipocedula, cedula,telefono1,telefono2, direccioncliente,fecha,numerocotizacion, ventana, categoria,color, alto, ancho, cedazo, cierres,curva,cantidad,totaldatagrid,codigo,nombre,subtotalaccesorios,subtotalalumino,subtotalvidrio,descuentodigi,descuento,ivadigi,iva,subtotal,total) VALUES (@ids,@nombrecliente,@email,@tipocedula,@cedula,@telefono1,@telefono2,@direccioncliente,@fecha,@numerocotizacion,@ventana,@categoria,@color,@alto,@ancho,@cedazo,@cierres,@curva,@cantidad,@totaldatagrid,@codigo,@nombre,@subtotalaccesorios,@subtotalalumino,@subtotalvidrio,@descuentodigi,@descuento,@ivadigi,@iva,@subtotal,@total)", con)

                    For Each fila In dgvaccesorios.Rows
                        cmd.Parameters.Clear()
                        cmd.Parameters.AddWithValue("@ids", Convert.ToInt32(lblnumerocotizador.Text))
                        cmd.Parameters.AddWithValue("@nombrecliente", lblnameclient.Text)
                        cmd.Parameters.AddWithValue("@cedula", Convert.ToInt32(lblnumberid.Text))
                        cmd.Parameters.AddWithValue("@tipocedula", lbltipocedula.Text)
                        cmd.Parameters.AddWithValue("@email", lblemail.Text)
                        cmd.Parameters.AddWithValue("@telefono1", Convert.ToInt32(lblnumbercel.Text))
                        cmd.Parameters.AddWithValue("@telefono2", Convert.ToInt32(lblnumbertel.Text))
                        cmd.Parameters.AddWithValue("@direccioncliente", lbldireccion.Text)
                        cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(lblfechanow.Text))
                        cmd.Parameters.AddWithValue("@numerocotizacion", Convert.ToInt32(lblnumerocotizador.Text))
                        cmd.Parameters.AddWithValue("@ventana", ComboBoxtipoventana.Text)
                        cmd.Parameters.AddWithValue("@categoria", ComboBoxcategoria.Text)
                        cmd.Parameters.AddWithValue("@color", ComboBoxColor.Text)
                        cmd.Parameters.AddWithValue("@alto", txtboxalt.Text)
                        cmd.Parameters.AddWithValue("@ancho", txtboxanch.Text)
                        If txtboxcedazo.Text <> String.Empty Then
                            cmd.Parameters.AddWithValue("@cedazo", txtboxcedazo.Text)
                            'MessageBox.Show("Por aqui pase cesazo")
                        Else
                            cmd.Parameters.AddWithValue("@cedazo", 0)
                            'MessageBox.Show("Por aqui pasecedazo else ")
                        End If
                        If txtboxcierres.Text <> String.Empty Then
                            cmd.Parameters.AddWithValue("@cierres", txtboxcierres.Text)
                            'MessageBox.Show("Por aqui pase cierres")
                        Else
                            cmd.Parameters.AddWithValue("@cierres", 0)
                            'MessageBox.Show("Por aqui pase cierres else")
                        End If
                        If txtboxcurva.Text <> String.Empty Then
                            cmd.Parameters.AddWithValue("@curva", txtboxcurva.Text)
                            'MessageBox.Show("Por aqui pase curva")
                        Else
                            cmd.Parameters.AddWithValue("@curva", 0)
                            'MessageBox.Show("Por aqui pase curva else")
                        End If
                        'dentro del datagrid

                        cmd.Parameters.AddWithValue("@nombre", Convert.ToString(fila.Cells("Nombre").Value))
                        cmd.Parameters.AddWithValue("@cantidad", Convert.ToDouble(fila.Cells("cantidadaccesorios").Value))
                        cmd.Parameters.AddWithValue("@totaldatagrid", Convert.ToDouble(fila.Cells("totalacce").Value))
                        cmd.Parameters.AddWithValue("@codigo", Convert.ToString(fila.Cells("Código").Value))
                        'MessageBox.Show("Pasando los datos del datagrid")
                        'datos cotizador
                        cmd.Parameters.AddWithValue("@subtotalaccesorios", Convert.ToDouble(lblsubtotalaccesorios.Text))
                        cmd.Parameters.AddWithValue("@subtotalalumino", Convert.ToDouble(lblsubtotalaluminio.Text))
                        cmd.Parameters.AddWithValue("@subtotalvidrio", Convert.ToDouble(lblsubtotalvidrios.Text))
                        cmd.Parameters.AddWithValue("@descuentodigi", Convert.ToInt32(txtboxdescuento.Text))
                        cmd.Parameters.AddWithValue("@descuento", Convert.ToDouble(lbldescuento.Text))
                        'MessageBox.Show("Por aqui paso descuentos ando")
                        cmd.Parameters.AddWithValue("@ivadigi", Convert.ToInt32(txtboxiva.Text))
                        cmd.Parameters.AddWithValue("@iva", Convert.ToDouble(lblIVA.Text))
                        cmd.Parameters.AddWithValue("@subtotal", Convert.ToDouble(lblsubtotalfinal.Text))
                        cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lbltotal.Text))
                        'MessageBox.Show("Por aqui pase terminado el for de accesoros")
                        'cmd.ExecuteNonQuery()
                        For Each filamateria In dgvMateriales.Rows
                            'cmd.Parameters.Clear()
                            cmd.Parameters.AddWithValue("@ids", Convert.ToInt32(lblnumerocotizador.Text))
                            cmd.Parameters.AddWithValue("@nombrecliente", lblnameclient.Text)
                            cmd.Parameters.AddWithValue("@cedula", Convert.ToInt32(lblnumberid.Text))
                            cmd.Parameters.AddWithValue("@tipocedula", lbltipocedula.Text)
                            cmd.Parameters.AddWithValue("@email", lblemail.Text)
                            cmd.Parameters.AddWithValue("@telefono1", Convert.ToInt32(lblnumbercel.Text))
                            cmd.Parameters.AddWithValue("@telefono2", Convert.ToInt32(lblnumbertel.Text))
                            cmd.Parameters.AddWithValue("@direccioncliente", lbldireccion.Text)
                            cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(lblfechanow.Text))
                            cmd.Parameters.AddWithValue("@numerocotizacion", Convert.ToInt32(lblnumerocotizador.Text))
                            cmd.Parameters.AddWithValue("@ventana", ComboBoxtipoventana.Text)
                            cmd.Parameters.AddWithValue("@categoria", ComboBoxcategoria.Text)
                            cmd.Parameters.AddWithValue("@color", ComboBoxColor.Text)
                            cmd.Parameters.AddWithValue("@alto", txtboxalt.Text)
                            cmd.Parameters.AddWithValue("@ancho", txtboxanch.Text)
                            If txtboxcedazo.Text <> String.Empty Then
                                cmd.Parameters.AddWithValue("@cedazo", txtboxcedazo.Text)
                                'MessageBox.Show("Por aqui pase ")
                            Else
                                cmd.Parameters.AddWithValue("@cedazo", 0)
                                'MessageBox.Show("Por aqui pase ")
                            End If
                            If txtboxcierres.Text <> String.Empty Then
                                cmd.Parameters.AddWithValue("@cierres", txtboxcierres.Text)
                            Else
                                cmd.Parameters.AddWithValue("@cierres", 0)
                            End If
                            If txtboxcurva.Text <> String.Empty Then
                                cmd.Parameters.AddWithValue("@curva", txtboxcurva.Text)
                            Else
                                cmd.Parameters.AddWithValue("@curva", 0)
                            End If
                            'dentro del datagrid
                            cmd.Parameters.AddWithValue("@nombre", Convert.ToString(filamateria.Cells("Nombre").Value))
                            cmd.Parameters.AddWithValue("@cantidad", Convert.ToDouble(filamateria.Cells("cantidad").Value))
                            cmd.Parameters.AddWithValue("@totaldatagrid", Convert.ToDouble(filamateria.Cells("Total").Value))
                            cmd.Parameters.AddWithValue("@codigo", Convert.ToString(filamateria.Cells("Código").Value))
                            'datos cotizador

                            cmd.Parameters.AddWithValue("@subtotalaccesorios", Convert.ToDouble(lblsubtotalaccesorios.Text))
                            cmd.Parameters.AddWithValue("@subtotalalumino", Convert.ToDouble(lblsubtotalaluminio.Text))
                            cmd.Parameters.AddWithValue("@subtotalvidrio", Convert.ToDouble(lblsubtotalvidrios.Text))
                            cmd.Parameters.AddWithValue("@descuentodigi", Convert.ToInt32(txtboxdescuento.Text))
                            cmd.Parameters.AddWithValue("@descuento", Convert.ToDouble(lbldescuento.Text))
                            cmd.Parameters.AddWithValue("@ivadigi", Convert.ToInt32(txtboxiva.Text))
                            cmd.Parameters.AddWithValue("@iva", Convert.ToDouble(lblIVA.Text))
                            cmd.Parameters.AddWithValue("@subtotal", Convert.ToDouble(lblsubtotalfinal.Text))
                            cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lbltotal.Text))
                            '    cmd.ExecuteNonQuery()
                            'Next
                            For Each filavidrios In vidriosdgv.Rows
                                'cmd.Parameters.Clear()
                                cmd.Parameters.AddWithValue("@ids", Convert.ToInt32(lblnumerocotizador.Text))
                                cmd.Parameters.AddWithValue("@nombrecliente", lblnameclient.Text)
                                cmd.Parameters.AddWithValue("@cedula", Convert.ToInt32(lblnumberid.Text))
                                cmd.Parameters.AddWithValue("@tipocedula", lbltipocedula.Text)
                                cmd.Parameters.AddWithValue("@email", lblemail.Text)
                                cmd.Parameters.AddWithValue("@telefono1", Convert.ToInt32(lblnumbercel.Text))
                                cmd.Parameters.AddWithValue("@telefono2", Convert.ToInt32(lblnumbertel.Text))
                                cmd.Parameters.AddWithValue("@direccioncliente", lbldireccion.Text)
                                cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(lblfechanow.Text))
                                cmd.Parameters.AddWithValue("@numerocotizacion", Convert.ToInt32(lblnumerocotizador.Text))
                                cmd.Parameters.AddWithValue("@ventana", ComboBoxtipoventana.Text)
                                cmd.Parameters.AddWithValue("@categoria", ComboBoxcategoria.Text)
                                cmd.Parameters.AddWithValue("@color", ComboBoxColor.Text)
                                cmd.Parameters.AddWithValue("@alto", txtboxalt.Text)
                                cmd.Parameters.AddWithValue("@ancho", txtboxanch.Text)
                                If txtboxcedazo.Text <> String.Empty Then
                                    cmd.Parameters.AddWithValue("@cedazo", txtboxcedazo.Text)
                                Else
                                    cmd.Parameters.AddWithValue("@cedazo", 0)
                                End If
                                If txtboxcierres.Text <> String.Empty Then
                                    cmd.Parameters.AddWithValue("@cierres", txtboxcierres.Text)
                                Else
                                    cmd.Parameters.AddWithValue("@cierres", 0)
                                End If
                                If txtboxcurva.Text <> String.Empty Then
                                    cmd.Parameters.AddWithValue("@curva", txtboxcurva.Text)
                                Else
                                    cmd.Parameters.AddWithValue("@curva", 0)
                                End If
                                'dentro del datagrid

                                cmd.Parameters.AddWithValue("@nombre", Convert.ToString(filavidrios.Cells("ProductoNombre").Value))
                                cmd.Parameters.AddWithValue("@cantidad", Convert.ToDouble(filavidrios.Cells("Cantidadvidrio").Value))
                                cmd.Parameters.AddWithValue("@totaldatagrid", Convert.ToDouble(filavidrios.Cells("totalvidrio").Value))
                                cmd.Parameters.AddWithValue("@codigo", Convert.ToString(filavidrios.Cells("Codigo").Value))
                                'datos cotizador
                                cmd.Parameters.AddWithValue("@subtotalaccesorios", Convert.ToDouble(lblsubtotalaccesorios.Text))
                                cmd.Parameters.AddWithValue("@subtotalalumino", Convert.ToDouble(lblsubtotalaluminio.Text))
                                cmd.Parameters.AddWithValue("@subtotalvidrio", Convert.ToDouble(lblsubtotalvidrios.Text))
                                cmd.Parameters.AddWithValue("@descuentodigi", Convert.ToInt32(txtboxdescuento.Text))
                                cmd.Parameters.AddWithValue("@descuento", Convert.ToDouble(lbldescuento.Text))
                                cmd.Parameters.AddWithValue("@ivadigi", Convert.ToInt32(txtboxiva.Text))
                                cmd.Parameters.AddWithValue("@iva", Convert.ToDouble(lblIVA.Text))
                                cmd.Parameters.AddWithValue("@subtotal", Convert.ToDouble(lblsubtotalfinal.Text))
                                cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lbltotal.Text))
                                cmd.ExecuteNonQuery()
                            Next
                        Next
                    Next

                    con.Close()
                    MsgBox("Se realizo la cotización correctamente")
                    Dim respuesta As DialogResult
                    Dim urldefactura, reportenumero As String
                    Dim reprotenumero As Integer
                    reprotenumero = lblnumerocotizador.Text
                    reportenumero = Val(reprotenumero)
                    urldefactura = dominio + cotizacion + reportenumero + uplus
                    respuesta = MessageBox.Show("La cotización se genero en el siguiente enlace" + urldefactura, "Deseas abrir la cotizacón?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                    If respuesta = DialogResult.Yes Then
                        System.Diagnostics.Process.Start(urldefactura)

                    End If
                    ocultar()


                Else
                    MessageBox.Show("Se produjo un error(Verifique si hay datos vacidos)", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show("ERROR AL GUARDAR LOS DATOS EN NUBE " + ex.Message)
            End Try
        End If



    End Sub

    Private Sub txtboxalt_TextChanged(sender As Object, e As EventArgs) Handles txtboxalt.TextChanged

    End Sub

    Private Sub btnelimnar_Click(sender As Object, e As EventArgs) Handles btnelimnar.Click
        If vidriosdgv.CurrentRow Is Nothing Then
            MessageBox.Show("No hay más filas que eliminar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)


        Else
            Dim FilaSeleccionada As Integer = vidriosdgv.CurrentRow.Index
            If vidriosdgv.Rows.Count > 0 Then
                vidriosdgv.Rows.Remove(vidriosdgv.Rows(FilaSeleccionada))

            Else
                MessageBox.Show("No hay más filas que eliminar", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If


        End If
    End Sub





    'Private Sub btncotizacion_Click(sender As Object, e As EventArgs) Handles btncotizacion.Click




    '    '##############################################################################################################
    '    If dgvlineas.Rows.Count > 0 Then
    '        Dim dt As New DataTable
    '        Dim repuesta As DialogResult

    '        repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
    '        If repuesta = DialogResult.Yes Then
    '            Try
    '                con = New NpgsqlConnection(cadenaConexion)
    '                con.Open()
    '                cmd = New NpgsqlCommand("INSERT INTO public.facturacion_facturador(nombrecliente, cedulacliente, tipocedula, correocliente, telefono1, telefono2, direccion, numerofac, fecha, productos, cant, precioc, subtotal, descuentodigi, ivadigi, descuento,metodopago, iva, total) VALUES (@nombrecliente, @cedulacliente, @tipocedula, @correocliente, @telefono1, @telefono2, @direccion, @numerofac, @fecha, @productos, @cant, @precioc, @subtotal, @descuentodigi, @ivadigi, @descuento,@metodopago,@iva, @total)", con)

    '                For Each fila In dgvlineas.Rows
    '                    cmd.Parameters.Clear()
    '                    cmd.Parameters.AddWithValue("@productos", Convert.ToString(fila.Cells("ProductosServicios").Value))
    '                    cmd.Parameters.AddWithValue("@cant", Convert.ToDouble(fila.Cells("Cantidad").Value))
    '                    cmd.Parameters.AddWithValue("@precioc", Convert.ToDouble(fila.Cells("Precio").Value))
    '                    cmd.Parameters.AddWithValue("@nombrecliente", lblnameclient.Text)
    '                    cmd.Parameters.AddWithValue("@cedulacliente", Convert.ToInt32(lblnumberid.Text))
    '                    cmd.Parameters.AddWithValue("@tipocedula", lbltipocedula.Text)
    '                    cmd.Parameters.AddWithValue("@correocliente", lblemail.Text)
    '                    cmd.Parameters.AddWithValue("@telefono1", Convert.ToInt32(lblnumbercel.Text))
    '                    cmd.Parameters.AddWithValue("@telefono2", Convert.ToInt32(lblnumbertel.Text))
    '                    cmd.Parameters.AddWithValue("@direccion", lbldireccion.Text)
    '                    cmd.Parameters.AddWithValue("@numerofac", Convert.ToInt32(lblnumerocotizador.Text))
    '                    cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(lbldatenow.Text))
    '                    cmd.Parameters.AddWithValue("@subtotal", Convert.ToDouble(lblsubtotal.Text))
    '                    cmd.Parameters.AddWithValue("@descuentodigi", Convert.ToDouble(txtboxdescuento.Text))
    '                    cmd.Parameters.AddWithValue("@ivadigi", Convert.ToDouble(txtboxiva.Text))
    '                    cmd.Parameters.AddWithValue("@descuento", Convert.ToDouble(lbldescuento.Text))
    '                    cmd.Parameters.AddWithValue("@metodopago", cmbselecionestadodelacotizacion.Text)
    '                    cmd.Parameters.AddWithValue("@iva", Convert.ToDouble(lblIVA.Text))
    '                    cmd.Parameters.AddWithValue("@total", Convert.ToDouble(lbltotal.Text))

    '                    cmd.ExecuteNonQuery()

    '                Next

    '                con.Close()
    '                MsgBox("Se realizo la factura")
    '                Dim respuesta As DialogResult
    '                respuesta = MessageBox.Show("La factura se genero en el siguiente enlace" + urldefactura, "Deseas abrir la factura?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
    '                If respuesta = DialogResult.Yes Then
    '                    System.Diagnostics.Process.Start(urldefactura)

    '                End If

    '            Catch ex As Exception
    '                MsgBox("No se pudo conectar a la base de datos a la hota de conectar los datos de la factura" + ex.ToString)
    '            End Try
    '        End If

    '    Else
    '        MessageBox.Show("No se admiten espacios vacios", "No se pueden dejar espacios Vacidos", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End If
    '    Me.Close()
    '    Dim frm As New frmcotizar
    '    If Me.Visible = False Then




    '    Else
    '        Me.Visible = False
    '        frm.ShowDialog()

    '    End If


    'End Sub
End Class