Public Class dashboardinventario
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
        ' Panel de reportes: botones del mismo ancho, sin los íconos que tapaban el texto
        For Each pic As PictureBox In {PictureBox1, PictureBox2, PictureBox3}
            pic.Visible = False
        Next
        Dim m As Integer = CInt(12 * Me.DeviceDpi / 96)
        Dim y As Integer = m
        For Each b As Button In {btnreportealuminio, btnreportevidrio, btnreporteaccesorios}
            b.Location = New Point(m, y)
            b.Width = panelsubmenu.ClientSize.Width - 2 * m
            b.TextAlign = ContentAlignment.MiddleCenter
            b.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            y = b.Bottom + m
        Next
    End Sub





    Private Sub frmdashboardinventario_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub VidriosToolStripMenuItem_Click(sender As Object, e As EventArgs)

        If frmtipodevidrios.Visible = True Then
            frmtipodevidrios.Visible = False
            frmtipodevidrios.Visible = True
        Else
            frmtipodevidrios.Show()
        End If
    End Sub

    Private Sub InventarioToolStripMenuItem_Click(sender As Object, e As EventArgs)

        If frmcotizar.Visible = True Then
            frmcotizar.Visible = False
            frmcotizar.Visible = True
        Else
            frmcotizar.Show()
        End If
    End Sub



    Private Sub AccesoriosToolStripMenuItem_Click(sender As Object, e As EventArgs)
        If frmaccesorios.Visible = True Then
            frmaccesorios.Visible = False
            frmaccesorios.Visible = True
        Else
            frmaccesorios.Show()
        End If


    End Sub

    Private Sub AdminToolStripMenuItem_Click(sender As Object, e As EventArgs)
        If frmadmin.Visible = True Then
            frmadmin.Visible = False
            frmadmin.Visible = True
        Else
            frmadmin.Show()
        End If
    End Sub

    'Private Sub UsuariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles Usuariosmenu.Click
    '    If frmuser.Visible = True Then
    '        frmuser.Visible = False
    '        frmuser.Visible = True
    '    Else
    '        frmuser.Show()
    '    End If
    'End Sub

    Private Sub AbrirFormHija(ByVal formhija As Object)
        If Me.panelcontenedor.Controls.Count > 0 Then Me.panelcontenedor.Controls.RemoveAt(0)
        Dim fh As Form = formhija

        fh.TopLevel = False
        fh.Dock = DockStyle.Fill

        Me.panelcontenedor.Controls.Add(fh)
        Me.panelcontenedor.Tag = fh
        fh.Show()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnaluminio.Click
        AbrirFormHija(New frmMateriales)
    End Sub

    'Private Sub btncategoria_Click(sender As Object, e As EventArgs)
    '    AbrirFormHija(New frmcategoria)


    'End Sub

    Private Sub btnaccesorios_Click(sender As Object, e As EventArgs) Handles btnaccesorios.Click
        AbrirFormHija(New frmaccesorios)

    End Sub

    Private Sub btnvidrio_Click(sender As Object, e As EventArgs) Handles btnvidrio.Click
        AbrirFormHija(New frmtipodevidrios)
    End Sub



    Private Sub btnreportealuminio_Click(sender As Object, e As EventArgs) Handles btnreportealuminio.Click
        AbrirFormHija(frmreporteAluminio)
    End Sub

    Private Sub btnreportevidrio_Click(sender As Object, e As EventArgs) Handles btnreportevidrio.Click
        AbrirFormHija(frmreportevidrio)
    End Sub

    Private Sub btnreporteaccesorios_Click(sender As Object, e As EventArgs) Handles btnreporteaccesorios.Click
        AbrirFormHija(frmreporteaccesorios)
    End Sub


End Class