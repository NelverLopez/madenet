Imports Npgsql
Public Class frmbuscarvidrio
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Dim con As NpgsqlConnection
    Dim cmd As NpgsqlCommand
    Private Sub frmbuscarvidrio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatosvidrios()
        lblalto.Text = frmcotizador.txtboxalt.Text
        lblancho.Text = frmcotizador.txtboxanch.Text

    End Sub

    Sub CargarDatosvidrios()
        Dim dt As New DataTable
        Try

            con = New NpgsqlConnection(cadenaConexion)
            con.Open()

            Using adaptador As New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",precio AS ""Precio"" FROM ""DataBase_tipovidrio"" ", con)
                'Fecha,Fecha_Salida,Hora_Entrada,Hora_Salida,Tiempo_Total,Tarifa
                adaptador.Fill(dt)
            End Using
            dgvmateriales.DataSource = dt

            con.Close()
        Catch ex As Exception
            MessageBox.Show("ERROR AL CARGAR DATOS de vidriosv " + ex.Message)
        End Try
    End Sub
    'Buscador para los vidrios
    Sub buscador(ByVal buscador As String, ByVal dgv As DataGridView)

        Dim adaptador As New NpgsqlDataAdapter
        Dim dt As New DataTable
        Try
            adaptador = New NpgsqlDataAdapter("SELECT ID,codigo AS ""Código"",nombre AS ""Nombre"",color AS ""Color"",ligue""Categoría"",lamina AS ""Lamina metro cuadraro"",precio AS ""Precio"",""desc"" AS ""Descripción"",fecha  AS ""Fecha"" FROM ""DataBase_tipovidrio""  WHERE LOWER(nombre) LIKE LOWER('" & "%" + buscador + "%" & "') OR LOWER(codigo) LIKE LOWER('" & "%" + buscador + "%" & "')OR LOWER(ligue) LIKE LOWER('" & "%" + buscador + "%" & "')", con)

            dt = New DataTable
            adaptador.Fill(dt)
            dgv.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error Realizar la consulta dinamica en la grilla: " + ex.ToString)

        End Try

    End Sub
    'Sub Marcador(sender As Object, e As DataGridViewCellEventArgs) Handles dgvvidriosCellClic
    '    Try
    '        If e.RowIndex >= 0 Then
    '            Dim row As DataGridViewRow
    '            row = Me.dgvvidriosRows(e.RowIndex)
    '            lblid.Text = row.Cells("id").Value.ToString

    '        End If
    '    Catch ex As Exception
    '        MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
    '    End Try
    'End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim repuesta As DialogResult
        repuesta = MessageBox.Show("¿Desea salir?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
        If repuesta = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    Sub Marcador(sender As Object, e As DataGridViewCellEventArgs) Handles dgvmateriales.CellClick
        Try
            If e.RowIndex >= 0 Then
                Dim row As DataGridViewRow
                row = Me.dgvmateriales.Rows(e.RowIndex)
                lblid.Text = row.Cells("id").Value.ToString

            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo conectar a la base de datos.dgvClientes" + ex.Message)
        End Try
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txtboxbuscador.TextChanged
        buscador(txtboxbuscador.Text, dgvmateriales)
    End Sub
    Private Sub dgvvidrios_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvmateriales.CellDoubleClick
        Dim row As DataGridViewRow

        If e.RowIndex >= 0 Then
            Try
                row = dgvmateriales.Rows(e.RowIndex)
                Dim productoname, Codigo As String
                Dim cantidadvidrio, totalvidrio, altovi, anchovi As Double
                Dim precio As Double
                altovi = Val(lblalto.Text)
                anchovi = Val(lblancho.Text)
                cantidadvidrio = altovi * anchovi
                precio = row.Cells("Precio").Value.ToString
                totalvidrio = precio * cantidadvidrio


                productoname = row.Cells("Nombre").Value.ToString
                Codigo = row.Cells("Código").Value.ToString
                frmcotizador.vidriosdgv.Rows.Add(Codigo, cantidadvidrio, productoname, totalvidrio)



                MessageBox.Show("Se agrego el vidrio", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Information)
                'frmcotizar2.dgvvidrios.Rows.Add(codigo, cantidadvidrios, nombre, totalvidrios)
                'frmcotizar2.dgvvidrios.Rows.Add()
                Me.Close()
                frmcotizador.subtotalesdatagrid()

            Catch ex As Exception
                MessageBox.Show("Error Agregar datos dgvvidrios: " + ex.ToString)
            End Try
        Else
            MessageBox.Show("Error else: ")


        End If



    End Sub

End Class