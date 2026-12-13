Public Class frmsettingsgeneral
    Private Sub Tema_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Tema.Aplicar(Me)
    End Sub

    Private Sub frmsettingsgeneral_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If frmdasprincipal.lblnumerol.Text = 1 Then
            btnusers.Visible = False
            btncotizador.Visible = False
            btnfacturador.Visible = False


        End If
        If frmdasprincipal.lblnumerol.Text = 2 Then
            btnusers.Visible = False
            btninventario.Visible = False
        End If
        If frmdasprincipal.lblnumerol.Text = 3 Then
            btnusers.Visible = False

        End If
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

    Private Sub btninventario_Click(sender As Object, e As EventArgs) Handles btninventario.Click
        AbrirFormHija(New frminventariosettings)
    End Sub

    Private Sub btncotizador_Click(sender As Object, e As EventArgs) Handles btnfacturador.Click
        AbrirFormHija(New frmfacturadorsettings)
    End Sub

    Private Sub btncotizador_Click_1(sender As Object, e As EventArgs) Handles btncotizador.Click
        AbrirFormHija(New frmsettingscotizador)
    End Sub

    Private Sub btnusers_Click(sender As Object, e As EventArgs) Handles btnusers.Click
        AbrirFormHija(New frmadmin)
    End Sub

    Private Sub panelcontenedor_Paint(sender As Object, e As PaintEventArgs) Handles panelcontenedor.Paint

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class