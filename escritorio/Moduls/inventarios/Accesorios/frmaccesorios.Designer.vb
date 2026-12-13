<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmaccesorios
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim Label1 As System.Windows.Forms.Label
        Dim lblrelacion As System.Windows.Forms.Label
        Dim NombreLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmaccesorios))
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblcolorstock1 = New System.Windows.Forms.GroupBox()
        Me.dgvAccesorios = New System.Windows.Forms.DataGridView()
        Me.lblcolor = New System.Windows.Forms.Label()
        Me.cmboxcolor = New System.Windows.Forms.ComboBox()
        Me.txtboxcodigo = New System.Windows.Forms.TextBox()
        Me.txtboxprecio = New System.Windows.Forms.TextBox()
        Me.lblprecio = New System.Windows.Forms.Label()
        Me.cantbox = New System.Windows.Forms.TextBox()
        Me.lblnull = New System.Windows.Forms.Label()
        Me.lblcategoria = New System.Windows.Forms.Label()
        Me.cmboxligue = New System.Windows.Forms.ComboBox()
        Me.lblcantidad = New System.Windows.Forms.Label()
        Me.btnmodificar = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblbuscardor = New System.Windows.Forms.Label()
        Me.lblid = New System.Windows.Forms.Label()
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.txtboxdesc = New System.Windows.Forms.TextBox()
        Me.txtboxnombre = New System.Windows.Forms.TextBox()
        Me.btnactualizar = New System.Windows.Forms.Button()
        Me.txtbox_search = New System.Windows.Forms.TextBox()
        Me.btnIngresar = New System.Windows.Forms.Button()
        Me.GroupBoxagreardatos = New System.Windows.Forms.GroupBox()
        Me.lblcolorstock = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dgvstockaccesorios = New System.Windows.Forms.DataGridView()
        Me.lblid2 = New System.Windows.Forms.Label()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblcate = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lbldesc = New System.Windows.Forms.Label()
        Me.lblnombre = New System.Windows.Forms.Label()
        Me.lblcodigo = New System.Windows.Forms.Label()
        Me.btnagregar = New System.Windows.Forms.Button()
        Me.lblregistroviejo = New System.Windows.Forms.Label()
        Me.blb = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtboxagregarstok = New System.Windows.Forms.TextBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtboxbuscarstock = New System.Windows.Forms.TextBox()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.RadioButtonaumentarstock = New System.Windows.Forms.RadioButton()
        Me.RadioButtoncrear = New System.Windows.Forms.RadioButton()
        Me.lbltitulo = New System.Windows.Forms.Label()
        Me.horayfecha = New System.Windows.Forms.Timer(Me.components)
        Me.lblidincrementar = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        lblrelacion = New System.Windows.Forms.Label()
        NombreLabel = New System.Windows.Forms.Label()
        Me.lblcolorstock1.SuspendLayout()
        CType(Me.dgvAccesorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxagreardatos.SuspendLayout()
        CType(Me.dgvstockaccesorios, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(18, 100)
        Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(67, 18)
        Label1.TabIndex = 86
        Label1.Text = "Codigo:"
        '
        'lblrelacion
        '
        lblrelacion.AutoSize = True
        lblrelacion.Location = New System.Drawing.Point(11, 348)
        lblrelacion.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        lblrelacion.Name = "lblrelacion"
        lblrelacion.Size = New System.Drawing.Size(103, 18)
        lblrelacion.TabIndex = 68
        lblrelacion.Text = "Descripción:"
        '
        'NombreLabel
        '
        NombreLabel.AutoSize = True
        NombreLabel.Location = New System.Drawing.Point(18, 144)
        NombreLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        NombreLabel.Name = "NombreLabel"
        NombreLabel.Size = New System.Drawing.Size(73, 18)
        NombreLabel.TabIndex = 66
        NombreLabel.Text = "Nombre:"
        '
        'lblcolorstock1
        '
        Me.lblcolorstock1.Controls.Add(Me.dgvAccesorios)
        Me.lblcolorstock1.Controls.Add(Me.lblcolor)
        Me.lblcolorstock1.Controls.Add(Me.cmboxcolor)
        Me.lblcolorstock1.Controls.Add(Label1)
        Me.lblcolorstock1.Controls.Add(Me.txtboxcodigo)
        Me.lblcolorstock1.Controls.Add(Me.txtboxprecio)
        Me.lblcolorstock1.Controls.Add(Me.lblprecio)
        Me.lblcolorstock1.Controls.Add(Me.cantbox)
        Me.lblcolorstock1.Controls.Add(Me.lblnull)
        Me.lblcolorstock1.Controls.Add(Me.lblcategoria)
        Me.lblcolorstock1.Controls.Add(Me.cmboxligue)
        Me.lblcolorstock1.Controls.Add(Me.lblcantidad)
        Me.lblcolorstock1.Controls.Add(Me.btnmodificar)
        Me.lblcolorstock1.Controls.Add(Me.PictureBox1)
        Me.lblcolorstock1.Controls.Add(Me.lblbuscardor)
        Me.lblcolorstock1.Controls.Add(Me.lblid)
        Me.lblcolorstock1.Controls.Add(Me.btneliminar)
        Me.lblcolorstock1.Controls.Add(lblrelacion)
        Me.lblcolorstock1.Controls.Add(Me.txtboxdesc)
        Me.lblcolorstock1.Controls.Add(NombreLabel)
        Me.lblcolorstock1.Controls.Add(Me.txtboxnombre)
        Me.lblcolorstock1.Controls.Add(Me.btnactualizar)
        Me.lblcolorstock1.Controls.Add(Me.txtbox_search)
        Me.lblcolorstock1.Controls.Add(Me.btnIngresar)
        Me.lblcolorstock1.Location = New System.Drawing.Point(3, 53)
        Me.lblcolorstock1.Name = "lblcolorstock1"
        Me.lblcolorstock1.Size = New System.Drawing.Size(964, 522)
        Me.lblcolorstock1.TabIndex = 70
        Me.lblcolorstock1.TabStop = False
        Me.lblcolorstock1.Text = "Crear"
        Me.lblcolorstock1.Visible = False
        '
        'dgvAccesorios
        '
        Me.dgvAccesorios.AllowUserToAddRows = False
        Me.dgvAccesorios.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvAccesorios.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvAccesorios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvAccesorios.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvAccesorios.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvAccesorios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvAccesorios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvAccesorios.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvAccesorios.Location = New System.Drawing.Point(451, 105)
        Me.dgvAccesorios.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvAccesorios.Name = "dgvAccesorios"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvAccesorios.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvAccesorios.Size = New System.Drawing.Size(500, 257)
        Me.dgvAccesorios.TabIndex = 90
        '
        'lblcolor
        '
        Me.lblcolor.AutoSize = True
        Me.lblcolor.Location = New System.Drawing.Point(18, 209)
        Me.lblcolor.Name = "lblcolor"
        Me.lblcolor.Size = New System.Drawing.Size(55, 18)
        Me.lblcolor.TabIndex = 89
        Me.lblcolor.Text = "Color:"
        '
        'cmboxcolor
        '
        Me.cmboxcolor.FormattingEnabled = True
        Me.cmboxcolor.Items.AddRange(New Object() {""})
        Me.cmboxcolor.Location = New System.Drawing.Point(126, 206)
        Me.cmboxcolor.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmboxcolor.Name = "cmboxcolor"
        Me.cmboxcolor.Size = New System.Drawing.Size(173, 26)
        Me.cmboxcolor.TabIndex = 3
        '
        'txtboxcodigo
        '
        Me.txtboxcodigo.Location = New System.Drawing.Point(126, 94)
        Me.txtboxcodigo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxcodigo.Name = "txtboxcodigo"
        Me.txtboxcodigo.Size = New System.Drawing.Size(105, 24)
        Me.txtboxcodigo.TabIndex = 0
        '
        'txtboxprecio
        '
        Me.txtboxprecio.Location = New System.Drawing.Point(119, 293)
        Me.txtboxprecio.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxprecio.Name = "txtboxprecio"
        Me.txtboxprecio.Size = New System.Drawing.Size(148, 24)
        Me.txtboxprecio.TabIndex = 5
        '
        'lblprecio
        '
        Me.lblprecio.AutoSize = True
        Me.lblprecio.Location = New System.Drawing.Point(13, 296)
        Me.lblprecio.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblprecio.Name = "lblprecio"
        Me.lblprecio.Size = New System.Drawing.Size(62, 18)
        Me.lblprecio.TabIndex = 84
        Me.lblprecio.Text = "Precio:"
        '
        'cantbox
        '
        Me.cantbox.Location = New System.Drawing.Point(126, 176)
        Me.cantbox.Margin = New System.Windows.Forms.Padding(4)
        Me.cantbox.Name = "cantbox"
        Me.cantbox.Size = New System.Drawing.Size(105, 24)
        Me.cantbox.TabIndex = 2
        '
        'lblnull
        '
        Me.lblnull.AutoSize = True
        Me.lblnull.Location = New System.Drawing.Point(1005, 368)
        Me.lblnull.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnull.Name = "lblnull"
        Me.lblnull.Size = New System.Drawing.Size(17, 18)
        Me.lblnull.TabIndex = 82
        Me.lblnull.Text = "0"
        Me.lblnull.Visible = False
        '
        'lblcategoria
        '
        Me.lblcategoria.AutoSize = True
        Me.lblcategoria.Location = New System.Drawing.Point(2, 252)
        Me.lblcategoria.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblcategoria.Name = "lblcategoria"
        Me.lblcategoria.Size = New System.Drawing.Size(149, 18)
        Me.lblcategoria.TabIndex = 81
        Me.lblcategoria.Text = "Agregar Categoría:"
        '
        'cmboxligue
        '
        Me.cmboxligue.FormattingEnabled = True
        Me.cmboxligue.Location = New System.Drawing.Point(151, 249)
        Me.cmboxligue.Margin = New System.Windows.Forms.Padding(4)
        Me.cmboxligue.Name = "cmboxligue"
        Me.cmboxligue.Size = New System.Drawing.Size(180, 26)
        Me.cmboxligue.TabIndex = 4
        '
        'lblcantidad
        '
        Me.lblcantidad.AutoSize = True
        Me.lblcantidad.Location = New System.Drawing.Point(18, 180)
        Me.lblcantidad.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblcantidad.Name = "lblcantidad"
        Me.lblcantidad.Size = New System.Drawing.Size(79, 18)
        Me.lblcantidad.TabIndex = 79
        Me.lblcantidad.Text = "Cantidad:"
        '
        'btnmodificar
        '
        Me.btnmodificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnmodificar.Enabled = False
        Me.btnmodificar.ForeColor = System.Drawing.Color.Black
        Me.btnmodificar.Location = New System.Drawing.Point(306, 466)
        Me.btnmodificar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnmodificar.Name = "btnmodificar"
        Me.btnmodificar.Size = New System.Drawing.Size(112, 28)
        Me.btnmodificar.TabIndex = 10
        Me.btnmodificar.Text = "Modificar"
        Me.btnmodificar.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(884, 75)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(42, 25)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 75
        Me.PictureBox1.TabStop = False
        '
        'lblbuscardor
        '
        Me.lblbuscardor.AutoSize = True
        Me.lblbuscardor.Location = New System.Drawing.Point(488, 55)
        Me.lblbuscardor.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblbuscardor.Name = "lblbuscardor"
        Me.lblbuscardor.Size = New System.Drawing.Size(66, 18)
        Me.lblbuscardor.TabIndex = 74
        Me.lblbuscardor.Text = "Buscar:"
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(421, 105)
        Me.lblid.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(24, 18)
        Me.lblid.TabIndex = 73
        Me.lblid.Text = "ID"
        '
        'btneliminar
        '
        Me.btneliminar.BackColor = System.Drawing.Color.Red
        Me.btneliminar.ForeColor = System.Drawing.Color.Black
        Me.btneliminar.Location = New System.Drawing.Point(341, 195)
        Me.btneliminar.Margin = New System.Windows.Forms.Padding(4)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(102, 73)
        Me.btneliminar.TabIndex = 72
        Me.btneliminar.Text = "Eliminar"
        Me.btneliminar.UseVisualStyleBackColor = False
        Me.btneliminar.Visible = False
        '
        'txtboxdesc
        '
        Me.txtboxdesc.Location = New System.Drawing.Point(115, 344)
        Me.txtboxdesc.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxdesc.Multiline = True
        Me.txtboxdesc.Name = "txtboxdesc"
        Me.txtboxdesc.Size = New System.Drawing.Size(334, 104)
        Me.txtboxdesc.TabIndex = 6
        '
        'txtboxnombre
        '
        Me.txtboxnombre.Location = New System.Drawing.Point(126, 138)
        Me.txtboxnombre.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxnombre.Name = "txtboxnombre"
        Me.txtboxnombre.Size = New System.Drawing.Size(173, 24)
        Me.txtboxnombre.TabIndex = 1
        '
        'btnactualizar
        '
        Me.btnactualizar.BackColor = System.Drawing.Color.Yellow
        Me.btnactualizar.ForeColor = System.Drawing.Color.Black
        Me.btnactualizar.Location = New System.Drawing.Point(341, 125)
        Me.btnactualizar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnactualizar.Name = "btnactualizar"
        Me.btnactualizar.Size = New System.Drawing.Size(102, 55)
        Me.btnactualizar.TabIndex = 9
        Me.btnactualizar.Text = "Actualizar"
        Me.btnactualizar.UseVisualStyleBackColor = False
        '
        'txtbox_search
        '
        Me.txtbox_search.Location = New System.Drawing.Point(493, 75)
        Me.txtbox_search.Margin = New System.Windows.Forms.Padding(4)
        Me.txtbox_search.Name = "txtbox_search"
        Me.txtbox_search.Size = New System.Drawing.Size(397, 24)
        Me.txtbox_search.TabIndex = 8
        '
        'btnIngresar
        '
        Me.btnIngresar.BackColor = System.Drawing.Color.Lime
        Me.btnIngresar.ForeColor = System.Drawing.Color.Black
        Me.btnIngresar.Location = New System.Drawing.Point(119, 466)
        Me.btnIngresar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnIngresar.Name = "btnIngresar"
        Me.btnIngresar.Size = New System.Drawing.Size(112, 28)
        Me.btnIngresar.TabIndex = 7
        Me.btnIngresar.Text = "Registrar"
        Me.btnIngresar.UseVisualStyleBackColor = False
        '
        'GroupBoxagreardatos
        '
        Me.GroupBoxagreardatos.Controls.Add(Me.lblcolorstock)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label3)
        Me.GroupBoxagreardatos.Controls.Add(Me.dgvstockaccesorios)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblid2)
        Me.GroupBoxagreardatos.Controls.Add(Me.lbltotal)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label8)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblcate)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label6)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label5)
        Me.GroupBoxagreardatos.Controls.Add(Me.lbldesc)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblnombre)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblcodigo)
        Me.GroupBoxagreardatos.Controls.Add(Me.btnagregar)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblregistroviejo)
        Me.GroupBoxagreardatos.Controls.Add(Me.blb)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label2)
        Me.GroupBoxagreardatos.Controls.Add(Me.txtboxagregarstok)
        Me.GroupBoxagreardatos.Controls.Add(Me.PictureBox2)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label7)
        Me.GroupBoxagreardatos.Controls.Add(Me.txtboxbuscarstock)
        Me.GroupBoxagreardatos.Location = New System.Drawing.Point(9, 45)
        Me.GroupBoxagreardatos.Name = "GroupBoxagreardatos"
        Me.GroupBoxagreardatos.Size = New System.Drawing.Size(937, 301)
        Me.GroupBoxagreardatos.TabIndex = 73
        Me.GroupBoxagreardatos.TabStop = False
        Me.GroupBoxagreardatos.Text = "Agregar"
        Me.GroupBoxagreardatos.Visible = False
        '
        'lblcolorstock
        '
        Me.lblcolorstock.AutoSize = True
        Me.lblcolorstock.Location = New System.Drawing.Point(569, 162)
        Me.lblcolorstock.Name = "lblcolorstock"
        Me.lblcolorstock.Size = New System.Drawing.Size(55, 18)
        Me.lblcolorstock.TabIndex = 143
        Me.lblcolorstock.Text = "Color:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(515, 162)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(55, 18)
        Me.Label3.TabIndex = 142
        Me.Label3.Text = "Color:"
        '
        'dgvstockaccesorios
        '
        Me.dgvstockaccesorios.AllowUserToAddRows = False
        Me.dgvstockaccesorios.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        Me.dgvstockaccesorios.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvstockaccesorios.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvstockaccesorios.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvstockaccesorios.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvstockaccesorios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvstockaccesorios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvstockaccesorios.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvstockaccesorios.Location = New System.Drawing.Point(32, 110)
        Me.dgvstockaccesorios.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvstockaccesorios.Name = "dgvstockaccesorios"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvstockaccesorios.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvstockaccesorios.Size = New System.Drawing.Size(331, 139)
        Me.dgvstockaccesorios.TabIndex = 71
        '
        'lblid2
        '
        Me.lblid2.AutoSize = True
        Me.lblid2.Location = New System.Drawing.Point(5, 110)
        Me.lblid2.Name = "lblid2"
        Me.lblid2.Size = New System.Drawing.Size(24, 18)
        Me.lblid2.TabIndex = 141
        Me.lblid2.Text = "ID"
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(470, 222)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(46, 18)
        Me.lbltotal.TabIndex = 140
        Me.lbltotal.Text = "Total"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(443, 117)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(86, 18)
        Me.Label8.TabIndex = 139
        Me.Label8.Text = "Categoría:"
        '
        'lblcate
        '
        Me.lblcate.AutoSize = True
        Me.lblcate.Location = New System.Drawing.Point(527, 118)
        Me.lblcate.Name = "lblcate"
        Me.lblcate.Size = New System.Drawing.Size(86, 18)
        Me.lblcate.TabIndex = 138
        Me.lblcate.Text = "Categoría:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(443, 74)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(73, 18)
        Me.Label6.TabIndex = 137
        Me.Label6.Text = "Nombre:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(443, 95)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 18)
        Me.Label5.TabIndex = 136
        Me.Label5.Text = "Descripción:"
        '
        'lbldesc
        '
        Me.lbldesc.AutoSize = True
        Me.lbldesc.Location = New System.Drawing.Point(552, 95)
        Me.lbldesc.Name = "lbldesc"
        Me.lbldesc.Size = New System.Drawing.Size(98, 18)
        Me.lbldesc.TabIndex = 135
        Me.lbldesc.Text = "Descripción"
        '
        'lblnombre
        '
        Me.lblnombre.AutoSize = True
        Me.lblnombre.Location = New System.Drawing.Point(532, 74)
        Me.lblnombre.Name = "lblnombre"
        Me.lblnombre.Size = New System.Drawing.Size(73, 18)
        Me.lblnombre.TabIndex = 134
        Me.lblnombre.Text = "Nombre:"
        '
        'lblcodigo
        '
        Me.lblcodigo.AutoSize = True
        Me.lblcodigo.Location = New System.Drawing.Point(492, 42)
        Me.lblcodigo.Name = "lblcodigo"
        Me.lblcodigo.Size = New System.Drawing.Size(24, 18)
        Me.lblcodigo.TabIndex = 133
        Me.lblcodigo.Text = "ID"
        '
        'btnagregar
        '
        Me.btnagregar.BackColor = System.Drawing.Color.Lime
        Me.btnagregar.ForeColor = System.Drawing.Color.Black
        Me.btnagregar.Location = New System.Drawing.Point(495, 251)
        Me.btnagregar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnagregar.Name = "btnagregar"
        Me.btnagregar.Size = New System.Drawing.Size(99, 36)
        Me.btnagregar.TabIndex = 127
        Me.btnagregar.Text = "Agregar"
        Me.btnagregar.UseVisualStyleBackColor = False
        Me.btnagregar.Visible = False
        '
        'lblregistroviejo
        '
        Me.lblregistroviejo.AutoSize = True
        Me.lblregistroviejo.Location = New System.Drawing.Point(569, 137)
        Me.lblregistroviejo.Name = "lblregistroviejo"
        Me.lblregistroviejo.Size = New System.Drawing.Size(74, 18)
        Me.lblregistroviejo.TabIndex = 131
        Me.lblregistroviejo.Text = "Cantidad"
        '
        'blb
        '
        Me.blb.AutoSize = True
        Me.blb.Location = New System.Drawing.Point(443, 137)
        Me.blb.Name = "blb"
        Me.blb.Size = New System.Drawing.Size(130, 18)
        Me.blb.TabIndex = 130
        Me.blb.Text = "Cantidad Actual:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(435, 190)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(130, 18)
        Me.Label2.TabIndex = 129
        Me.Label2.Text = "Nuevo Registro:"
        '
        'txtboxagregarstok
        '
        Me.txtboxagregarstok.Location = New System.Drawing.Point(572, 188)
        Me.txtboxagregarstok.Name = "txtboxagregarstok"
        Me.txtboxagregarstok.Size = New System.Drawing.Size(100, 24)
        Me.txtboxagregarstok.TabIndex = 128
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(328, 64)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(37, 30)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 126
        Me.PictureBox2.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1, 42)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(66, 18)
        Me.Label7.TabIndex = 125
        Me.Label7.Text = "Buscar:"
        '
        'txtboxbuscarstock
        '
        Me.txtboxbuscarstock.Location = New System.Drawing.Point(32, 66)
        Me.txtboxbuscarstock.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtboxbuscarstock.Name = "txtboxbuscarstock"
        Me.txtboxbuscarstock.Size = New System.Drawing.Size(290, 24)
        Me.txtboxbuscarstock.TabIndex = 124
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(913, 25)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(54, 18)
        Me.lblFecha.TabIndex = 74
        Me.lblFecha.Text = "Fecha"
        '
        'RadioButtonaumentarstock
        '
        Me.RadioButtonaumentarstock.AutoSize = True
        Me.RadioButtonaumentarstock.Location = New System.Drawing.Point(204, 23)
        Me.RadioButtonaumentarstock.Name = "RadioButtonaumentarstock"
        Me.RadioButtonaumentarstock.Size = New System.Drawing.Size(136, 22)
        Me.RadioButtonaumentarstock.TabIndex = 72
        Me.RadioButtonaumentarstock.TabStop = True
        Me.RadioButtonaumentarstock.Text = "Ingresar Stock"
        Me.RadioButtonaumentarstock.UseVisualStyleBackColor = True
        '
        'RadioButtoncrear
        '
        Me.RadioButtoncrear.AutoSize = True
        Me.RadioButtoncrear.Location = New System.Drawing.Point(41, 23)
        Me.RadioButtoncrear.Name = "RadioButtoncrear"
        Me.RadioButtoncrear.Size = New System.Drawing.Size(155, 22)
        Me.RadioButtoncrear.TabIndex = 71
        Me.RadioButtoncrear.TabStop = True
        Me.RadioButtoncrear.Text = "Nuevo Accesorio"
        Me.RadioButtoncrear.UseVisualStyleBackColor = True
        '
        'lbltitulo
        '
        Me.lbltitulo.AutoSize = True
        Me.lbltitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitulo.Location = New System.Drawing.Point(454, 9)
        Me.lbltitulo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltitulo.Name = "lbltitulo"
        Me.lbltitulo.Size = New System.Drawing.Size(128, 25)
        Me.lbltitulo.TabIndex = 69
        Me.lbltitulo.Text = "Accesorios"
        '
        'horayfecha
        '
        Me.horayfecha.Enabled = True
        '
        'lblidincrementar
        '
        Me.lblidincrementar.AutoSize = True
        Me.lblidincrementar.Location = New System.Drawing.Point(952, 43)
        Me.lblidincrementar.Name = "lblidincrementar"
        Me.lblidincrementar.Size = New System.Drawing.Size(24, 18)
        Me.lblidincrementar.TabIndex = 144
        Me.lblidincrementar.Text = "ID"
        '
        'frmaccesorios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(994, 599)
        Me.Controls.Add(Me.lblidincrementar)
        Me.Controls.Add(Me.GroupBoxagreardatos)
        Me.Controls.Add(Me.lblcolorstock1)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.RadioButtonaumentarstock)
        Me.Controls.Add(Me.RadioButtoncrear)
        Me.Controls.Add(Me.lbltitulo)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmaccesorios"
        Me.Text = "frmaccesorios"
        Me.lblcolorstock1.ResumeLayout(False)
        Me.lblcolorstock1.PerformLayout()
        CType(Me.dgvAccesorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxagreardatos.ResumeLayout(False)
        Me.GroupBoxagreardatos.PerformLayout()
        CType(Me.dgvstockaccesorios, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblcolorstock1 As GroupBox
    Friend WithEvents dgvAccesorios As DataGridView
    Friend WithEvents lblcolor As Label
    Friend WithEvents cmboxcolor As ComboBox
    Friend WithEvents txtboxcodigo As TextBox
    Friend WithEvents txtboxprecio As TextBox
    Friend WithEvents lblprecio As Label
    Friend WithEvents cantbox As TextBox
    Friend WithEvents lblnull As Label
    Friend WithEvents lblcategoria As Label
    Friend WithEvents cmboxligue As ComboBox
    Friend WithEvents lblcantidad As Label
    Friend WithEvents btnmodificar As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblbuscardor As Label
    Friend WithEvents lblid As Label
    Friend WithEvents btneliminar As Button
    Friend WithEvents txtboxdesc As TextBox
    Friend WithEvents txtboxnombre As TextBox
    Friend WithEvents btnactualizar As Button
    Friend WithEvents txtbox_search As TextBox
    Friend WithEvents btnIngresar As Button
    Friend WithEvents GroupBoxagreardatos As GroupBox
    Friend WithEvents lblcolorstock As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents dgvstockaccesorios As DataGridView
    Friend WithEvents lblid2 As Label
    Friend WithEvents lbltotal As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblcate As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lbldesc As Label
    Friend WithEvents lblnombre As Label
    Friend WithEvents lblcodigo As Label
    Friend WithEvents btnagregar As Button
    Friend WithEvents lblregistroviejo As Label
    Friend WithEvents blb As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtboxagregarstok As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtboxbuscarstock As TextBox
    Friend WithEvents lblFecha As Label
    Friend WithEvents RadioButtonaumentarstock As RadioButton
    Friend WithEvents RadioButtoncrear As RadioButton
    Friend WithEvents lbltitulo As Label
    Friend WithEvents horayfecha As Timer
    Friend WithEvents lblidincrementar As Label
End Class
