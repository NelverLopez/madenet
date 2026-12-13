Imports Npgsql
Public Class frmbusquedavidrio
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmbusquedavidrio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatos()
    End Sub
    Sub CargarDatos()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()
            Using adaptador As New NpgsqlDataAdapter("SELECT codigo AS ""Código"",nombre as ""Nombre"", lamina as ""Stock"", color AS ""Color"",ligue ""Relacíon"",precio AS ""Precio"",fecha AS ""Fecha Actualización"" FROM ""DataBase_tipovidrio"" ", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvMateriales.DataSource = dt

            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS accesorios ..." + ex.Message)
        End Try
    End Sub
    Sub consulta_Dinamica(ByVal buscador As String, ByVal dgv As DataGridView)
        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT codigo AS ""Código"",nombre as ""Nombre"", lamina as ""Stock"", color AS ""Color"",ligue ""Relacíon"",precio AS ""Precio"",fecha AS ""Fecha Actualización"" FROM ""DataBase_tipovidrio"" WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')", con)
            '("Select Clientes.Numero_Cedula as 'ID del Cliente',Placa,Nombre,Clientes.Tiempo_Total'Horas Totales',Tarifa from Clientes where Clientes.Nombre like'" & "%" + buscador + "%" & "' or Clientes.Placa  like'" & "%" + buscador + "%" & "' or Clientes.Numero_Cedula like'" & "%" + buscador + "%" & "'  order by Nombre", con)
            'lblbuscardor por descripcion 
            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    Private Sub txt_search_TextChanged(sender As Object, e As EventArgs) Handles txtbox_search.TextChanged
        consulta_Dinamica(txtbox_search.Text, dgvMateriales)
    End Sub
    Private Sub dgvclientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvMateriales.CellDoubleClick
        Try

            Dim row As DataGridViewRow

            If e.RowIndex >= 0 Then
                row = Me.dgvMateriales.Rows(e.RowIndex)
                Dim precio As Double
                Dim codigo, nombre, color, cantidad, ligue As String
                Dim fechaing, fecharepor As Date
                Dim numeroreporte As Integer

                numeroreporte = Val(frmreportevidrio.lblnumeroreporte.Text)

                codigo = row.Cells("Código").Value.ToString
                nombre = row.Cells("Nombre").Value.ToString
                color = row.Cells("Color").Value.ToString
                cantidad = row.Cells("Stock").Value.ToString
                precio = row.Cells("Precio").Value.ToString
                ligue = row.Cells("Relacíon").Value.ToString
                fechaing = row.Cells("Fecha Actualización").Value.ToString
                fecharepor = frmreporteAluminio.lblfechahoy.Text

                frmreportevidrio.dgvreporte.Rows.Add(numeroreporte, codigo, nombre, color, cantidad, precio, ligue, fechaing, fecharepor)

                Me.Close()
            End If


        Catch ex As Exception
            MsgBox("ERROR a la hora de agregar datos en frmbuscar a reporte :" + ex.ToString)
        End Try

    End Sub
    Private Sub btn_salir_Click(sender As Object, e As EventArgs) Handles btn_salir.Click
        Dim repuesta As DialogResult
        repuesta = MessageBox.Show("¿Desea salir?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If repuesta = DialogResult.Yes Then
            Close()
        End If
    End Sub
End Class