Imports Npgsql
Public Class frmreporteaccesorios
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmreporteaccesorios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        numeroreporte()

    End Sub
    Private Sub hora_Tick(sender As Object, e As EventArgs) Handles horayfecha.Tick
        lblfechahoy.Text = DateTime.Now.ToShortDateString()

    End Sub
    Sub busquedaporfecha(valor As Boolean)
        lblfechafinal.Visible = valor
        lblfechainicio.Visible = valor
        DateTimePickerFechaFin.Visible = valor
        DateTimePickerFechaInicio.Visible = valor
        dgvMaterialesfecha.Visible = valor
        'GroupBoxfechareporte.Visible = valor

        dgvreporte.Rows.Clear()
    End Sub
    Sub cargadatosfecha(fechainical As String, fechafinal As String)
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT codigo AS ""Código"",nombre as ""Nombre"", cant as ""Stock"", color AS ""Color"",ligue ""Relación"",precio AS ""Precio"",fecha AS ""Fecha Actualización"" FROM ""DataBase_accesorios"" WHERE fecha BETWEEN @inicio AND @fin", con)
                adaptador.SelectCommand.Parameters.AddWithValue("@inicio", FechaDeTexto(fechainical))
                adaptador.SelectCommand.Parameters.AddWithValue("@fin", FechaDeTexto(fechafinal))
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvMaterialesfecha.DataSource = dt

            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS accesorios ..." + ex.Message)
        End Try
    End Sub
    Private Sub DateTimePickerFechaFin_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFechaFin.ValueChanged
        If DateTimePickerFechaInicio.Value <> DateTimePickerFechaFin.Value Then
            Dim fechai As Date = DateTimePickerFechaInicio.Value.ToShortDateString
            Dim fechaf As Date = DateTimePickerFechaFin.Value.ToShortDateString

            lblfechainicial.Text = fechai.ToString("yyyy/MM/dd/")
            lblfechafinal2.Text = fechaf.ToString("yyyy/MM/dd/")

            GroupBoxfechareporte.Visible = True
            cargadatosfecha(lblfechainicial.Text, lblfechafinal2.Text)

        Else
            MessageBox.Show("Las fechas no coinciden con los datos registrads", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End If
    End Sub
    Private Sub numeroreporte()
        Try
            Dim consulta As String
            Dim ds As DataSet
            Dim sqladaptador As New NpgsqlDataAdapter
            Dim registro As Double
            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            'consulta = "Select Factura_Ventas.numero_factura as 'id' From Factura_Ventas order by id desc " '"Select Factura_Ventas.numero_factura as ID from Factura_Ventas order by ID desc limit 1"
            consulta = "SELECT COALESCE(MAX(numreporte), 0) AS ""id"" FROM public.reportes_solicitud_reporte"
            sqladaptador = New NpgsqlDataAdapter(consulta, con)
            ds = New DataSet
            sqladaptador.Fill(ds, "Factura")
            registro = ds.Tables("Factura").Rows.Count
            If registro <> 0 Then
                lblnumeroreporte.Text = ds.Tables("Factura").Rows(0).Item("id") + 1
                con.Close()
            Else
                Dim cero As Integer = 0
                lblnumeroreporte.Text = cero

                'MsgBox("El numero de la cotizacion tubo hubo un error inesperado", vbCritical, "Aviso")
                con.Close()
            End If
        Catch ex As Exception
            MsgBox("No se pudo cargar el consecutivo id Factura" + ex.ToString)
        End Try
    End Sub
    Private Sub btnGenrarPdf_Click(sender As Object, e As EventArgs) Handles btnGenrarPdf.Click
        Dim dt As New DataTable
        Dim repuesta As DialogResult
        Dim urlseleccion, urlfecha, urltodo, reportenumero As String
        Dim reprotenumero As Integer
        reprotenumero = lblnumeroreporte.Text
        reportenumero = Val(reprotenumero)
        urlseleccion = dominio + reporte + "accesorios/" + reportenumero + "/seleccion" + uplus
        urlfecha = dominio + reporte + "accesorios/" + reportenumero + "/fecha" + uplus
        urltodo = dominio + reporte + "accesorios/" + "todo" + uplus

        If RadioButtonbusquedaseleccion.Checked = True Then

            If dgvreporte.Rows.Count > 0 Then
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try
                        Dim fila As DataGridViewRow = New DataGridViewRow()
                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO public.reportes_solicitud_reporte(numreporte,codigo,nombre,color,cant,precio,ligue,fechaing,fecharepor,nota) VALUES (@numreporte,@codigo,@nombre,@color,@cant,@precio,@ligue,@fechaing,@fecharepor,@nota)", con)

                        For Each fila In dgvreporte.Rows
                            cmd.Parameters.Clear()
                            cmd.Parameters.AddWithValue("@numreporte", Convert.ToInt16(fila.Cells("numreporte").Value))
                            cmd.Parameters.AddWithValue("@codigo", Convert.ToString(fila.Cells("Codigo").Value))
                            cmd.Parameters.AddWithValue("@nombre", Convert.ToString(fila.Cells("Nombre").Value))
                            cmd.Parameters.AddWithValue("@color", Convert.ToString(fila.Cells("Color").Value))
                            cmd.Parameters.AddWithValue("@cant", Convert.ToDouble(fila.Cells("Stock").Value))
                            cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(fila.Cells("Precio").Value))
                            cmd.Parameters.AddWithValue("@ligue", Convert.ToString(fila.Cells("Relacion").Value))
                            cmd.Parameters.AddWithValue("@fechaing", Convert.ToDateTime(fila.Cells("Fecha_actualizacion").Value))
                            cmd.Parameters.AddWithValue("@fecharepor", Convert.ToDateTime(fila.Cells("Fechareporte").Value))
                            cmd.Parameters.AddWithValue("@nota", txtboxnota.Text)
                            cmd.ExecuteNonQuery()

                        Next
                        MsgBox("Reporte realizando")

                        con.Close()
                        limpiarinputs()
                        numeroreporte()

                        Dim respuesta As DialogResult
                        respuesta = MessageBox.Show("El reporte generardo lo encontrara en el siguiente" + urlseleccion, "Deseas abrir el reporte ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If respuesta = DialogResult.Yes Then
                            System.Diagnostics.Process.Start(urlseleccion)

                        End If

                    Catch ex As Exception
                        MsgBox("No se pudo conectar a la base de datos a la hora de ingresar los datos de reporte" + ex.ToString)
                    End Try
                End If
            Else
                MessageBox.Show("No se encontro ningun dato", "No se pueden guardar datos vacidos", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        ElseIf RadioButtonPorFecha.Checked = True Then
            If dgvMaterialesfecha.Rows.Count > 0 Then
                repuesta = MessageBox.Show("Se guardara el registro escrito anteriormente", "Esta seguro que deseas Guardar el registro?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If repuesta = DialogResult.Yes Then
                    Try
                        Dim fila As DataGridViewRow = New DataGridViewRow()
                        con = New NpgsqlConnection(cadenaConexion)
                        con.Open()
                        cmd = New NpgsqlCommand("INSERT INTO public.reportes_solicitud_reporte(numreporte,codigo,nombre,color,cant,precio,ligue,fechaing,fecharepor,nota) VALUES (@numreporte,@codigo,@nombre,@color,@cant,@precio,@ligue,@fechaing,@fecharepor,@nota)", con)
                        Dim numreporte As Integer
                        numreporte = Val(lblnumeroreporte.Text)
                        Dim fechareporte As Date
                        fechareporte = lblfechahoy.Text
                        For Each fila In dgvMaterialesfecha.Rows
                            cmd.Parameters.Clear()
                            cmd.Parameters.AddWithValue("@numreporte", numreporte)
                            cmd.Parameters.AddWithValue("@codigo", Convert.ToString(fila.Cells("Código").Value))
                            cmd.Parameters.AddWithValue("@nombre", Convert.ToString(fila.Cells("Nombre").Value))
                            cmd.Parameters.AddWithValue("@color", Convert.ToString(fila.Cells("Color").Value))
                            cmd.Parameters.AddWithValue("@cant", Convert.ToDouble(fila.Cells("Stock").Value))
                            cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(fila.Cells("Precio").Value))
                            cmd.Parameters.AddWithValue("@ligue", Convert.ToString(fila.Cells("Relación").Value))
                            cmd.Parameters.AddWithValue("@fechaing", Convert.ToDateTime(fila.Cells("Fecha Actualización").Value))
                            cmd.Parameters.AddWithValue("@fecharepor", fechareporte)
                            cmd.Parameters.AddWithValue("@nota", txtboxnota.Text)
                            cmd.ExecuteNonQuery()

                        Next
                        MsgBox("Reporte por fechas realizando")

                        con.Close()
                        limpiarinputs()
                        numeroreporte()
                        Dim respuesta As DialogResult
                        respuesta = MessageBox.Show("El pdf generardo lo encontrara en el siguiente link: " + urlfecha, "Deseas abrir el pdf ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                        If respuesta = DialogResult.Yes Then
                            System.Diagnostics.Process.Start(urlfecha)

                        End If
                    Catch ex As Exception
                        MsgBox("No se pudo conectar a la base de datos a la hora de ingresar los datos de reporte" + ex.ToString)
                    End Try
                End If
            Else
                MessageBox.Show("No se encontro ningun dato", "No se pueden guardar datos vacidos", MessageBoxButtons.OK, MessageBoxIcon.Error)

            End If
        ElseIf RadioButtonTodo.Checked = True Then
            Dim respuesta As DialogResult

            respuesta = MessageBox.Show("El pdf generardo lo encontrara en el siguiente link: " + urlfecha, "Deseas abrir el pdf ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If respuesta = DialogResult.Yes Then
                System.Diagnostics.Process.Start(urltodo)

            End If
        End If
    End Sub
    Sub limpiarinputs()
        txtboxnota.Clear()
        dgvreporte.Rows.Clear()
    End Sub
    Private Sub btnbuscaraluminio_Click(sender As Object, e As EventArgs) Handles btnbuscaraluminio.Click
        Dim frm As New frmbusquedaaccesorios
        btnborrar.Visible = True
        frm.Show()
        If frm.Visible = True Then
            frm.Visible = False
            frm.Visible = True
        End If

    End Sub
    Private Sub RadioButtonbusquedaseleccion_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonbusquedaseleccion.CheckedChanged
        btnbuscaraluminio.Visible = True
        dgvreporte.Visible = True
        dgvMaterialesfecha.DataSource = ""
        dgvMaterialesfecha.Visible = False
        busquedaporfecha(valor:=False)
        Label1.Visible = True
        txtboxnota.Visible = True
        limpiarinputs()
    End Sub
    Private Sub RadioButtonPorFecha_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonPorFecha.CheckedChanged
        busquedaporfecha(valor:=True)
        btnborrar.Visible = False
        dgvreporte.Visible = False
        btnbuscaraluminio.Visible = False
        GroupBoxfechareporte.Visible = False
        DateTimePickerFechaInicio.ResetText()
        Label1.Visible = True
        txtboxnota.Visible = True

    End Sub
    Sub CargarDatosaccesoriosparatodo()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT codigo AS ""Código"",nombre as ""Nombre"", cant as ""Stock"", color AS ""Color"",ligue ""Relacíon"",precio AS ""Precio"" FROM ""DataBase_accesorios""", con)

                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvMaterialesfecha.DataSource = dt
            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS..." + ex.Message)
        End Try
    End Sub
    Private Sub RadioButtonTodo_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonTodo.CheckedChanged
        busquedaporfecha(valor:=False)
        dgvMaterialesfecha.Visible = True
        dgvreporte.Visible = False
        btnbuscaraluminio.Visible = False
        Label1.Visible = False
        txtboxnota.Visible = False
        CargarDatosaccesoriosparatodo()
    End Sub
    Private Sub btnborrar_Click(sender As Object, e As EventArgs) Handles btnborrar.Click
        Dim FilaSeleccionada As Integer = dgvreporte.CurrentRow.Index
        dgvreporte.Rows.Remove(dgvreporte.Rows(FilaSeleccionada))
    End Sub

    Private Sub DateTimePickerFechaInicio_ValueChanged(sender As Object, e As EventArgs) Handles DateTimePickerFechaInicio.ValueChanged

    End Sub
End Class