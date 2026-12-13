Public Class dashboardfacturador
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub


    Private Sub AbrirFormHija(ByVal formhija As Object)
        If Me.panelcontenedor.Controls.Count > 0 Then Me.panelcontenedor.Controls.RemoveAt(0)
        Dim fh As Form = formhija

        fh.TopLevel = False
        fh.Dock = DockStyle.Fill

        Me.panelcontenedor.Controls.Add(fh)
        Me.panelcontenedor.Tag = fh
        fh.Show()
    End Sub

    Private Sub btnaluminio_Click(sender As Object, e As EventArgs) Handles btnaluminio.Click
        AbrirFormHija(frmcotizar)
    End Sub

    Private Sub btnvidrio_Click(sender As Object, e As EventArgs) Handles btnvidrio.Click
        If frmclientes.Visible = True Then
            frmclientes.Close()
        Else
            frmclientes.ShowDialog()
        End If


    End Sub

    Private Sub panelcontenedor_Paint(sender As Object, e As PaintEventArgs) Handles panelcontenedor.Paint

    End Sub
End Class