Imports System.Drawing
Imports System.Windows.Forms

' Estilo visual de toda la aplicación.
' Cada formulario llama a Tema.Aplicar(Me) al cargarse: recorre sus controles y les da
' la misma tipografía, colores, botones planos y tablas, sin tocar los diseñadores.
Module Tema
    ' Paleta
    Public ReadOnly Marino As Color = Color.FromArgb(27, 60, 94)
    Public ReadOnly MarinoOscuro As Color = Color.FromArgb(19, 44, 70)
    Public ReadOnly MarinoClaro As Color = Color.FromArgb(39, 82, 124)
    Public ReadOnly Acento As Color = Color.FromArgb(46, 109, 164)
    Public ReadOnly AcentoHover As Color = Color.FromArgb(37, 92, 140)
    Public ReadOnly Fondo As Color = Color.FromArgb(240, 243, 247)
    Public ReadOnly Superficie As Color = Color.White
    Public ReadOnly Borde As Color = Color.FromArgb(214, 220, 228)
    Public ReadOnly Texto As Color = Color.FromArgb(31, 41, 51)
    Public ReadOnly TextoSuave As Color = Color.FromArgb(96, 108, 122)
    Public ReadOnly Exito As Color = Color.FromArgb(30, 132, 73)
    Public ReadOnly ExitoHover As Color = Color.FromArgb(24, 110, 60)
    Public ReadOnly Peligro As Color = Color.FromArgb(192, 57, 43)
    Public ReadOnly PeligroHover As Color = Color.FromArgb(160, 45, 34)
    Public ReadOnly Seleccion As Color = Color.FromArgb(214, 230, 245)

    Private Const Familia As String = "Segoe UI"

    Public Sub Aplicar(ByVal f As Form)
        f.SuspendLayout()
        f.BackColor = Fondo
        f.ForeColor = Texto
        CambiarFuente(f)
        Recorrer(f, Fondo)
        If f.TopLevel AndAlso f.FormBorderStyle = FormBorderStyle.None Then
            ' Ventanas sueltas sin borde: un marco para que no se pierdan sobre el fondo
            f.BackColor = Superficie
            AddHandler f.Paint, AddressOf DibujarMarco
            f.Invalidate()
        End If
        f.ResumeLayout(True)
    End Sub

    Private Sub DibujarMarco(ByVal sender As Object, ByVal e As PaintEventArgs)
        Dim f As Form = DirectCast(sender, Form)
        Using lapiz As New Pen(Borde, 1), barra As New SolidBrush(Marino)
            e.Graphics.FillRectangle(barra, 0, 0, f.ClientSize.Width, 4)
            e.Graphics.DrawRectangle(lapiz, 0, 0, f.ClientSize.Width - 1, f.ClientSize.Height - 1)
        End Using
    End Sub

    Private Sub Recorrer(ByVal padre As Control, ByVal fondoPadre As Color)
        For Each c As Control In padre.Controls
            CambiarFuente(c)
            Dim fondoHijos As Color = fondoPadre

            If TypeOf c Is DataGridView Then
                EstiloTabla(DirectCast(c, DataGridView))
            ElseIf TypeOf c Is Button Then
                EstiloBoton(DirectCast(c, Button), fondoPadre)
            ElseIf TypeOf c Is TextBox Then
                Dim t As TextBox = DirectCast(c, TextBox)
                t.BorderStyle = BorderStyle.FixedSingle
                If t.ReadOnly OrElse Not t.Enabled Then t.BackColor = Fondo Else t.BackColor = Superficie
                t.ForeColor = Texto
            ElseIf TypeOf c Is ComboBox Then
                Dim cb As ComboBox = DirectCast(c, ComboBox)
                cb.FlatStyle = FlatStyle.Standard
                cb.BackColor = Superficie
                cb.ForeColor = Texto
            ElseIf TypeOf c Is GroupBox Then
                c.BackColor = Superficie
                c.ForeColor = Marino
                ' Que el recuadro crezca si el texto nuevo ocupa más espacio
                Dim gb As GroupBox = DirectCast(c, GroupBox)
                gb.AutoSize = True
                gb.AutoSizeMode = AutoSizeMode.GrowOnly
                fondoHijos = Superficie
            ElseIf TypeOf c Is Panel Then
                fondoHijos = ColorDePanel(c, fondoPadre)
                c.BackColor = fondoHijos
            ElseIf TypeOf c Is Label Then
                EstiloEtiqueta(DirectCast(c, Label), fondoPadre)
            ElseIf TypeOf c Is RadioButton OrElse TypeOf c Is CheckBox Then
                c.BackColor = Color.Transparent
                c.ForeColor = If(EsOscuro(fondoPadre), Color.White, Texto)
            ElseIf TypeOf c Is DateTimePicker Then
                Dim d As DateTimePicker = DirectCast(c, DateTimePicker)
                d.CalendarTitleBackColor = Marino
                d.CalendarTitleForeColor = Color.White
            End If

            If c.HasChildren Then Recorrer(c, fondoHijos)
        Next
    End Sub

    ' Paneles: la barra lateral queda en azul marino; barras de herramientas y paneles de acciones en blanco.
    Private Function ColorDePanel(ByVal p As Control, ByVal fondoPadre As Color) As Color
        If p.Name.ToLower() = "panelmenu" Then Return Marino
        If p.Name.ToLower().Contains("contenedor") Then Return Fondo
        ' Barras de color fuerte (amarillo, vino, etc.) pasan a blanco; los paneles grises toman el fondo del padre
        Dim o As Color = p.BackColor
        Dim saturacion As Integer = Math.Max(o.R, Math.Max(o.G, o.B)) - Math.Min(o.R, Math.Min(o.G, o.B))
        If saturacion > 60 Then Return Superficie
        Return fondoPadre
    End Function

    Private Sub EstiloEtiqueta(ByVal l As Label, ByVal fondoPadre As Color)
        l.BackColor = Color.Transparent
        Dim oscuro As Boolean = EsOscuro(fondoPadre)
        Dim original As Color = l.ForeColor
        If l.Font.Size >= 15.0F Then
            ' Títulos
            l.ForeColor = If(oscuro, Color.White, Marino)
            l.Font = New Font(Familia, l.Font.Size, FontStyle.Bold)
        ElseIf original = Color.Red OrElse original.ToArgb() = Color.FromArgb(255, 0, 0).ToArgb() Then
            l.ForeColor = If(oscuro, Color.FromArgb(255, 160, 150), Peligro)
        ElseIf original = Color.Lime OrElse original = Color.Green OrElse original = Color.LawnGreen Then
            l.ForeColor = If(oscuro, Color.FromArgb(140, 220, 170), Exito)
        Else
            l.ForeColor = If(oscuro, Color.White, Texto)
        End If
        If l.Font.Size < 15.0F Then
            l.Font = New Font(Familia, Math.Max(8.5F, CSng(Math.Round(l.Font.Size * 0.95F * 4) / 4)), FontStyle.Regular)
        End If
    End Sub

    Private Sub EstiloBoton(ByVal b As Button, ByVal fondoPadre As Color)
        b.FlatStyle = FlatStyle.Flat
        b.Cursor = Cursors.Hand
        b.UseVisualStyleBackColor = False
        b.FlatAppearance.BorderSize = 0
        If b.Font.Underline Then b.Font = New Font(Familia, b.Font.Size, b.Font.Style And Not FontStyle.Underline)

        If EsOscuro(fondoPadre) Then
            ' Botones de la barra lateral
            b.BackColor = fondoPadre
            b.ForeColor = Color.White
            b.FlatAppearance.MouseOverBackColor = MarinoClaro
            b.FlatAppearance.MouseDownBackColor = MarinoOscuro
            Return
        End If

        Dim t As String = b.Text.Trim().ToLower()
        If t = "x" Then
            b.BackColor = Superficie
            b.ForeColor = TextoSuave
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 225, 222)
            b.Font = New Font(Familia, 10.0F, FontStyle.Bold)
        ElseIf t.StartsWith("eliminar") OrElse t.StartsWith("borrar") Then
            Relleno(b, Peligro, PeligroHover)
        ElseIf t.StartsWith("realizar") OrElse t.StartsWith("guardar") OrElse
               t.StartsWith("generar") OrElse t.StartsWith("ingresar") OrElse t.StartsWith("&ingresar") Then
            Relleno(b, Exito, ExitoHover)
        ElseIf t.StartsWith("hacer") OrElse t.StartsWith("crear") OrElse t.StartsWith("registrar") OrElse
               t.StartsWith("agregar") OrElse t.StartsWith("calcular") OrElse t.StartsWith("modificar") OrElse
               t.StartsWith("actualizar") OrElse t.StartsWith("nueva") OrElse t.StartsWith("cotizar") Then
            Relleno(b, Acento, AcentoHover)
        Else
            ' Secundario: blanco con borde
            b.BackColor = Superficie
            b.ForeColor = Marino
            b.FlatAppearance.BorderSize = 1
            b.FlatAppearance.BorderColor = Borde
            b.FlatAppearance.MouseOverBackColor = Seleccion
            b.FlatAppearance.MouseDownBackColor = Borde
        End If
        If b.Font.Size > 11.0F AndAlso b.Height < 40 Then b.Font = New Font(Familia, 10.0F, b.Font.Style)
        AjustarTexto(b)
    End Sub

    ' Baja la letra hasta que el texto quepa en el botón
    Private Sub AjustarTexto(ByVal b As Button)
        If b.Image IsNot Nothing OrElse String.IsNullOrEmpty(b.Text) Then Return
        Dim tam As Single = b.Font.Size
        Do While tam > 7.5F
            Dim medida As Size = TextRenderer.MeasureText(b.Text, New Font(Familia, tam, b.Font.Style))
            If medida.Width <= b.Width - 10 AndAlso medida.Height <= b.Height - 2 Then Exit Do
            tam -= 0.5F
        Loop
        If tam <> b.Font.Size Then b.Font = New Font(Familia, tam, b.Font.Style)
    End Sub

    Private Sub Relleno(ByVal b As Button, ByVal fondo As Color, ByVal hover As Color)
        b.BackColor = fondo
        b.ForeColor = Color.White
        b.FlatAppearance.MouseOverBackColor = hover
        b.FlatAppearance.MouseDownBackColor = hover
        b.Font = New Font(Familia, b.Font.Size, FontStyle.Bold)
    End Sub

    Public Sub EstiloTabla(ByVal g As DataGridView)
        g.BackgroundColor = Superficie
        g.BorderStyle = BorderStyle.None
        g.GridColor = Borde
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        g.EnableHeadersVisualStyles = False
        g.RowHeadersVisible = False
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        g.ColumnHeadersHeight = 30
        With g.ColumnHeadersDefaultCellStyle
            .BackColor = Marino
            .ForeColor = Color.White
            .SelectionBackColor = Marino
            .SelectionForeColor = Color.White
            .Font = New Font(Familia, 9.0F, FontStyle.Bold)
            .Padding = New Padding(4, 0, 4, 0)
        End With
        With g.DefaultCellStyle
            .BackColor = Superficie
            .ForeColor = Texto
            .SelectionBackColor = Seleccion
            .SelectionForeColor = Texto
            .Font = New Font(Familia, 9.0F, FontStyle.Regular)
            .Padding = New Padding(4, 0, 4, 0)
        End With
        With g.AlternatingRowsDefaultCellStyle
            .BackColor = Color.FromArgb(246, 248, 251)
            .ForeColor = Texto
            .SelectionBackColor = Seleccion
            .SelectionForeColor = Texto
            .Font = New Font(Familia, 9.0F, FontStyle.Regular)
        End With
        g.RowsDefaultCellStyle.BackColor = Superficie
        g.RowsDefaultCellStyle.ForeColor = Texto
        g.RowsDefaultCellStyle.SelectionBackColor = Seleccion
        g.RowsDefaultCellStyle.SelectionForeColor = Texto
        g.RowTemplate.Height = 24
        For Each fila As DataGridViewRow In g.Rows
            fila.Height = 24
            fila.DefaultCellStyle = Nothing
        Next
        ' Las columnas con estilo propio del diseñador quedan con los colores del tema
        For Each col As DataGridViewColumn In g.Columns
            col.DefaultCellStyle.BackColor = Color.Empty
            col.DefaultCellStyle.ForeColor = Color.Empty
            col.DefaultCellStyle.SelectionBackColor = Color.Empty
            col.DefaultCellStyle.SelectionForeColor = Color.Empty
            col.DefaultCellStyle.Font = Nothing
        Next
    End Sub

    Private Sub CambiarFuente(ByVal c As Control)
        If c.Font Is Nothing OrElse c.Font.Name = Familia Then Return
        ' Segoe UI se ve más grande que Microsoft Sans Serif al mismo tamaño
        Dim tam As Single = Math.Max(8.0F, CSng(Math.Round(c.Font.Size * 0.9F * 4) / 4))
        c.Font = New Font(Familia, tam, c.Font.Style)
    End Sub

    Public Function EsOscuro(ByVal c As Color) As Boolean
        Return (0.299 * c.R + 0.587 * c.G + 0.114 * c.B) < 140
    End Function
End Module
