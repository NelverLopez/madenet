Public Class frmdasprincipal
    Private ReadOnly indicador As New Panel()
    Private WithEvents btnsalir As New Button()
    Private ReadOnly lblmarca As New Label()
    Private ReadOnly lblrol As New Label()
    Private botonActivo As Button

    Private Sub frmdasprincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.lblnumerol.Text = 2 Then
            btninventario.Visible = False
            PictureBox3.Visible = False

        End If
        If Me.lblnumerol.Text = 1 Then
            btncotizar.Visible = False
            btnfacturar.Visible = False
            PictureBox4.Visible = False
            PictureBox6.Visible = False
        End If
        Tema.Aplicar(Me)
        ConfigurarMenu()
    End Sub

    ' Barra lateral: logo, nombre del rol, opciones del mismo tamaño y botón para cerrar sesión.
    Private Sub ConfigurarMenu()
        panelmenu.Width = 210
        panelmenu.BackColor = Tema.Marino
        For Each pic As PictureBox In {PictureBox3, PictureBox4, PictureBox5, PictureBox6}
            pic.Visible = False
        Next

        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.Size = New Size(64, 64)
        PictureBox1.Location = New Point(24, 24)

        lblmarca.Text = "Madenet"
        lblmarca.Font = New Font("Segoe UI", 15.0F, FontStyle.Bold)
        lblmarca.ForeColor = Color.White
        lblmarca.BackColor = Color.Transparent
        lblmarca.AutoSize = True
        lblmarca.Location = New Point(96, 30)
        panelmenu.Controls.Add(lblmarca)

        Dim rol As String
        Select Case CStr(lblnumerol.Text)
            Case "4" : rol = "Administrador"
            Case "3" : rol = "Operaciones"
            Case "2" : rol = "Ventas"
            Case "1" : rol = "Inventarios"
            Case Else : rol = ""
        End Select
        ' lblnumerol guarda el número de rol que leen otras pantallas; se oculta y se muestra el nombre
        lblnumerol.Visible = False
        lblrol.Text = rol
        lblrol.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        lblrol.ForeColor = Color.FromArgb(170, 190, 212)
        lblrol.BackColor = Color.Transparent
        lblrol.AutoSize = True
        lblrol.Location = New Point(98, 62)
        panelmenu.Controls.Add(lblrol)

        Dim y As Integer = 120
        For Each b As Button In {btninventario, btncotizar, btnfacturar, btnconfigurar}
            If Not b.Visible Then Continue For
            b.Location = New Point(0, y)
            b.Size = New Size(panelmenu.Width, 46)
            b.TextAlign = ContentAlignment.MiddleLeft
            b.Padding = New Padding(24, 0, 0, 0)
            b.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular)
            b.Image = Nothing
            y += 46
        Next

        indicador.BackColor = Color.FromArgb(120, 180, 235)
        indicador.Size = New Size(4, 46)
        indicador.Visible = False
        panelmenu.Controls.Add(indicador)

        btnsalir.Text = "Cerrar sesión"
        btnsalir.Dock = DockStyle.Bottom
        btnsalir.Height = 46
        btnsalir.TextAlign = ContentAlignment.MiddleLeft
        btnsalir.Padding = New Padding(24, 0, 0, 0)
        btnsalir.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        btnsalir.FlatStyle = FlatStyle.Flat
        btnsalir.FlatAppearance.BorderSize = 0
        btnsalir.FlatAppearance.MouseOverBackColor = Tema.MarinoClaro
        btnsalir.BackColor = Tema.MarinoOscuro
        btnsalir.ForeColor = Color.FromArgb(200, 215, 230)
        btnsalir.Cursor = Cursors.Hand
        panelmenu.Controls.Add(btnsalir)
    End Sub

    Private Sub MarcarActivo(ByVal b As Button)
        If botonActivo IsNot Nothing Then
            botonActivo.BackColor = Tema.Marino
            botonActivo.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular)
        End If
        botonActivo = b
        b.BackColor = Tema.MarinoClaro
        b.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        indicador.Location = New Point(0, b.Top)
        indicador.Visible = True
        indicador.BringToFront()
    End Sub

    Private Sub btnsalir_Click(sender As Object, e As EventArgs) Handles btnsalir.Click
        Me.Close()
    End Sub

    Private Sub AbrirFormHija(ByVal formhija As Object)
        If Me.panelcontenedor.Controls.Count > 0 Then Me.panelcontenedor.Controls.RemoveAt(0)
        Dim fh As Form = formhija
        fh.TopLevel = False
        fh.FormBorderStyle = FormBorderStyle.None
        fh.Dock = DockStyle.Fill
        Me.panelcontenedor.Controls.Add(fh)
        Me.panelcontenedor.Tag = fh
        fh.Show()
    End Sub

    Private Sub btninventario_Click(sender As Object, e As EventArgs) Handles btninventario.Click
        MarcarActivo(btninventario)
        AbrirFormHija(New dashboardinventario)

    End Sub

    Private Sub btnconfigurar_Click(sender As Object, e As EventArgs) Handles btnconfigurar.Click
        MarcarActivo(btnconfigurar)
        AbrirFormHija(New frmsettingsgeneral)
    End Sub

    Private Sub btncotizar_Click(sender As Object, e As EventArgs) Handles btncotizar.Click
        MarcarActivo(btncotizar)
        AbrirFormHija(frmcotizador)

    End Sub

    Private Sub btnfacturar_Click(sender As Object, e As EventArgs) Handles btnfacturar.Click
        MarcarActivo(btnfacturar)
        AbrirFormHija(New dashboardfacturador)
    End Sub
End Class
