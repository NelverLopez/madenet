<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMateriales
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
        Dim Label4 As System.Windows.Forms.Label
        Dim Label1 As System.Windows.Forms.Label
        Dim DescripcionLabel As System.Windows.Forms.Label
        Dim lblcantidad As System.Windows.Forms.Label
        Dim NombreLabel As System.Windows.Forms.Label
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMateriales))
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.horayfecha = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBoxagregarmaterial = New System.Windows.Forms.GroupBox()
        Me.txtboxprecio = New System.Windows.Forms.TextBox()
        Me.lblcolor = New System.Windows.Forms.Label()
        Me.cmboxcolor = New System.Windows.Forms.ComboBox()
        Me.dgvMateriales = New System.Windows.Forms.DataGridView()
        Me.txtboxcodigo = New System.Windows.Forms.TextBox()
        Me.btnclear = New System.Windows.Forms.Button()
        Me.btnregistrar = New System.Windows.Forms.Button()
        Me.cantbox = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblbuscardor = New System.Windows.Forms.Label()
        Me.txtbox_search = New System.Windows.Forms.TextBox()
        Me.lblcategoria = New System.Windows.Forms.Label()
        Me.cmboxligue = New System.Windows.Forms.ComboBox()
        Me.btnmodificar = New System.Windows.Forms.Button()
        Me.lblid = New System.Windows.Forms.Label()
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.txtboxdesc = New System.Windows.Forms.TextBox()
        Me.txtboxnombre = New System.Windows.Forms.TextBox()
        Me.btnactualizar = New System.Windows.Forms.Button()
        Me.GroupBoxagreardatos = New System.Windows.Forms.GroupBox()
        Me.lblcolorstock1 = New System.Windows.Forms.Label()
        Me.lblc = New System.Windows.Forms.Label()
        Me.dgvstockmateriales = New System.Windows.Forms.DataGridView()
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
        Me.RadioButtonagregarstock = New System.Windows.Forms.RadioButton()
        Me.RadioButtonagregarmaterial = New System.Windows.Forms.RadioButton()
        Me.lbltitulo = New System.Windows.Forms.Label()
        Me.lblidincrementar = New System.Windows.Forms.Label()
        Label4 = New System.Windows.Forms.Label()
        Label1 = New System.Windows.Forms.Label()
        DescripcionLabel = New System.Windows.Forms.Label()
        lblcantidad = New System.Windows.Forms.Label()
        NombreLabel = New System.Windows.Forms.Label()
        Me.GroupBoxagregarmaterial.SuspendLayout()
        CType(Me.dgvMateriales, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxagreardatos.SuspendLayout()
        CType(Me.dgvstockmateriales, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label4
        '
        Label4.AutoSize = True
        Label4.Location = New System.Drawing.Point(85, 53)
        Label4.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Label4.Name = "Label4"
        Label4.Size = New System.Drawing.Size(62, 18)
        Label4.TabIndex = 85
        Label4.Text = "Código"
        '
        'Label1
        '
        Label1.AutoSize = True
        Label1.Location = New System.Drawing.Point(85, 226)
        Label1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Label1.Name = "Label1"
        Label1.Size = New System.Drawing.Size(62, 18)
        Label1.TabIndex = 78
        Label1.Text = "Precio:"
        '
        'DescripcionLabel
        '
        DescripcionLabel.AutoSize = True
        DescripcionLabel.Location = New System.Drawing.Point(55, 259)
        DescripcionLabel.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        DescripcionLabel.Name = "DescripcionLabel"
        DescripcionLabel.Size = New System.Drawing.Size(103, 18)
        DescripcionLabel.TabIndex = 66
        DescripcionLabel.Text = "Descripcion:"
        '
        'lblcantidad
        '
        lblcantidad.AutoSize = True
        lblcantidad.Location = New System.Drawing.Point(80, 118)
        lblcantidad.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        lblcantidad.Name = "lblcantidad"
        lblcantidad.Size = New System.Drawing.Size(79, 18)
        lblcantidad.TabIndex = 65
        lblcantidad.Text = "Cantidad:"
        '
        'NombreLabel
        '
        NombreLabel.AutoSize = True
        NombreLabel.Location = New System.Drawing.Point(82, 85)
        NombreLabel.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        NombreLabel.Name = "NombreLabel"
        NombreLabel.Size = New System.Drawing.Size(73, 18)
        NombreLabel.TabIndex = 64
        NombreLabel.Text = "Nombre:"
        '
        'horayfecha
        '
        Me.horayfecha.Enabled = True
        '
        'GroupBoxagregarmaterial
        '
        Me.GroupBoxagregarmaterial.Controls.Add(Me.txtboxprecio)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.lblcolor)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.cmboxcolor)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.dgvMateriales)
        Me.GroupBoxagregarmaterial.Controls.Add(Label4)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.txtboxcodigo)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.btnclear)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.btnregistrar)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.cantbox)
        Me.GroupBoxagregarmaterial.Controls.Add(Label1)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.PictureBox1)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.lblbuscardor)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.txtbox_search)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.lblcategoria)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.cmboxligue)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.btnmodificar)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.lblid)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.btneliminar)
        Me.GroupBoxagregarmaterial.Controls.Add(DescripcionLabel)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.txtboxdesc)
        Me.GroupBoxagregarmaterial.Controls.Add(lblcantidad)
        Me.GroupBoxagregarmaterial.Controls.Add(NombreLabel)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.txtboxnombre)
        Me.GroupBoxagregarmaterial.Controls.Add(Me.btnactualizar)
        Me.GroupBoxagregarmaterial.Location = New System.Drawing.Point(14, 68)
        Me.GroupBoxagregarmaterial.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.GroupBoxagregarmaterial.Name = "GroupBoxagregarmaterial"
        Me.GroupBoxagregarmaterial.Padding = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.GroupBoxagregarmaterial.Size = New System.Drawing.Size(1014, 458)
        Me.GroupBoxagregarmaterial.TabIndex = 65
        Me.GroupBoxagregarmaterial.TabStop = False
        Me.GroupBoxagregarmaterial.Text = "Crear"
        Me.GroupBoxagregarmaterial.Visible = False
        '
        'txtboxprecio
        '
        Me.txtboxprecio.Location = New System.Drawing.Point(162, 223)
        Me.txtboxprecio.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtboxprecio.Name = "txtboxprecio"
        Me.txtboxprecio.Size = New System.Drawing.Size(118, 24)
        Me.txtboxprecio.TabIndex = 7
        '
        'lblcolor
        '
        Me.lblcolor.AutoSize = True
        Me.lblcolor.Location = New System.Drawing.Point(80, 149)
        Me.lblcolor.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblcolor.Name = "lblcolor"
        Me.lblcolor.Size = New System.Drawing.Size(55, 18)
        Me.lblcolor.TabIndex = 87
        Me.lblcolor.Text = "Color:"
        '
        'cmboxcolor
        '
        Me.cmboxcolor.FormattingEnabled = True
        Me.cmboxcolor.Items.AddRange(New Object() {""})
        Me.cmboxcolor.Location = New System.Drawing.Point(160, 149)
        Me.cmboxcolor.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.cmboxcolor.Name = "cmboxcolor"
        Me.cmboxcolor.Size = New System.Drawing.Size(199, 26)
        Me.cmboxcolor.TabIndex = 5
        '
        'dgvMateriales
        '
        Me.dgvMateriales.AllowUserToAddRows = False
        Me.dgvMateriales.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvMateriales.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvMateriales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvMateriales.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvMateriales.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvMateriales.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvMateriales.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvMateriales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvMateriales.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvMateriales.Location = New System.Drawing.Point(459, 76)
        Me.dgvMateriales.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dgvMateriales.Name = "dgvMateriales"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvMateriales.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvMateriales.Size = New System.Drawing.Size(547, 297)
        Me.dgvMateriales.TabIndex = 72
        '
        'txtboxcodigo
        '
        Me.txtboxcodigo.Location = New System.Drawing.Point(158, 50)
        Me.txtboxcodigo.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.txtboxcodigo.Name = "txtboxcodigo"
        Me.txtboxcodigo.Size = New System.Drawing.Size(108, 24)
        Me.txtboxcodigo.TabIndex = 2
        '
        'btnclear
        '
        Me.btnclear.BackColor = System.Drawing.Color.Yellow
        Me.btnclear.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnclear.Location = New System.Drawing.Point(28, 327)
        Me.btnclear.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btnclear.Name = "btnclear"
        Me.btnclear.Size = New System.Drawing.Size(110, 35)
        Me.btnclear.TabIndex = 22
        Me.btnclear.Text = "Limpiar"
        Me.btnclear.UseVisualStyleBackColor = False
        '
        'btnregistrar
        '
        Me.btnregistrar.BackColor = System.Drawing.Color.Lime
        Me.btnregistrar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnregistrar.Location = New System.Drawing.Point(158, 386)
        Me.btnregistrar.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btnregistrar.Name = "btnregistrar"
        Me.btnregistrar.Size = New System.Drawing.Size(101, 31)
        Me.btnregistrar.TabIndex = 9
        Me.btnregistrar.Text = "Registrar"
        Me.btnregistrar.UseVisualStyleBackColor = False
        '
        'cantbox
        '
        Me.cantbox.Location = New System.Drawing.Point(160, 116)
        Me.cantbox.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.cantbox.Name = "cantbox"
        Me.cantbox.Size = New System.Drawing.Size(73, 24)
        Me.cantbox.TabIndex = 4
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(812, 47)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(41, 28)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 76
        Me.PictureBox1.TabStop = False
        '
        'lblbuscardor
        '
        Me.lblbuscardor.AutoSize = True
        Me.lblbuscardor.Location = New System.Drawing.Point(488, 26)
        Me.lblbuscardor.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblbuscardor.Name = "lblbuscardor"
        Me.lblbuscardor.Size = New System.Drawing.Size(66, 18)
        Me.lblbuscardor.TabIndex = 75
        Me.lblbuscardor.Text = "Buscar:"
        '
        'txtbox_search
        '
        Me.txtbox_search.Location = New System.Drawing.Point(491, 47)
        Me.txtbox_search.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.txtbox_search.Name = "txtbox_search"
        Me.txtbox_search.Size = New System.Drawing.Size(311, 24)
        Me.txtbox_search.TabIndex = 10
        '
        'lblcategoria
        '
        Me.lblcategoria.AutoSize = True
        Me.lblcategoria.Location = New System.Drawing.Point(19, 185)
        Me.lblcategoria.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblcategoria.Name = "lblcategoria"
        Me.lblcategoria.Size = New System.Drawing.Size(149, 18)
        Me.lblcategoria.TabIndex = 72
        Me.lblcategoria.Text = "Agregar Categoría:"
        '
        'cmboxligue
        '
        Me.cmboxligue.FormattingEnabled = True
        Me.cmboxligue.Location = New System.Drawing.Point(167, 182)
        Me.cmboxligue.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.cmboxligue.Name = "cmboxligue"
        Me.cmboxligue.Size = New System.Drawing.Size(213, 26)
        Me.cmboxligue.TabIndex = 6
        '
        'btnmodificar
        '
        Me.btnmodificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnmodificar.ForeColor = System.Drawing.Color.Black
        Me.btnmodificar.Location = New System.Drawing.Point(285, 386)
        Me.btnmodificar.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btnmodificar.Name = "btnmodificar"
        Me.btnmodificar.Size = New System.Drawing.Size(110, 33)
        Me.btnmodificar.TabIndex = 0
        Me.btnmodificar.Text = "Modificar"
        Me.btnmodificar.UseVisualStyleBackColor = False
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(429, 355)
        Me.lblid.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(24, 18)
        Me.lblid.TabIndex = 69
        Me.lblid.Text = "ID"
        '
        'btneliminar
        '
        Me.btneliminar.BackColor = System.Drawing.Color.Red
        Me.btneliminar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btneliminar.Location = New System.Drawing.Point(362, 107)
        Me.btneliminar.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(91, 43)
        Me.btneliminar.TabIndex = 11
        Me.btneliminar.Text = "Eliminar"
        Me.btneliminar.UseVisualStyleBackColor = False
        Me.btneliminar.Visible = False
        '
        'txtboxdesc
        '
        Me.txtboxdesc.Location = New System.Drawing.Point(162, 253)
        Me.txtboxdesc.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.txtboxdesc.Multiline = True
        Me.txtboxdesc.Name = "txtboxdesc"
        Me.txtboxdesc.Size = New System.Drawing.Size(253, 121)
        Me.txtboxdesc.TabIndex = 8
        '
        'txtboxnombre
        '
        Me.txtboxnombre.Location = New System.Drawing.Point(160, 83)
        Me.txtboxnombre.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.txtboxnombre.Name = "txtboxnombre"
        Me.txtboxnombre.Size = New System.Drawing.Size(166, 24)
        Me.txtboxnombre.TabIndex = 3
        '
        'btnactualizar
        '
        Me.btnactualizar.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnactualizar.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.btnactualizar.Location = New System.Drawing.Point(362, 50)
        Me.btnactualizar.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btnactualizar.Name = "btnactualizar"
        Me.btnactualizar.Size = New System.Drawing.Size(91, 50)
        Me.btnactualizar.TabIndex = 11
        Me.btnactualizar.Text = "Actualizar"
        Me.btnactualizar.UseVisualStyleBackColor = False
        '
        'GroupBoxagreardatos
        '
        Me.GroupBoxagreardatos.Controls.Add(Me.lblcolorstock1)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblc)
        Me.GroupBoxagreardatos.Controls.Add(Me.dgvstockmateriales)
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
        Me.GroupBoxagreardatos.Location = New System.Drawing.Point(5, 45)
        Me.GroupBoxagreardatos.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.GroupBoxagreardatos.Name = "GroupBoxagreardatos"
        Me.GroupBoxagreardatos.Padding = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.GroupBoxagreardatos.Size = New System.Drawing.Size(1023, 278)
        Me.GroupBoxagreardatos.TabIndex = 68
        Me.GroupBoxagreardatos.TabStop = False
        Me.GroupBoxagreardatos.Text = "Agregar"
        Me.GroupBoxagreardatos.Visible = False
        '
        'lblcolorstock1
        '
        Me.lblcolorstock1.AutoSize = True
        Me.lblcolorstock1.Location = New System.Drawing.Point(557, 149)
        Me.lblcolorstock1.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblcolorstock1.Name = "lblcolorstock1"
        Me.lblcolorstock1.Size = New System.Drawing.Size(50, 18)
        Me.lblcolorstock1.TabIndex = 143
        Me.lblcolorstock1.Text = "Color"
        '
        'lblc
        '
        Me.lblc.AutoSize = True
        Me.lblc.Location = New System.Drawing.Point(492, 147)
        Me.lblc.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblc.Name = "lblc"
        Me.lblc.Size = New System.Drawing.Size(55, 18)
        Me.lblc.TabIndex = 142
        Me.lblc.Text = "Color:"
        '
        'dgvstockmateriales
        '
        Me.dgvstockmateriales.AllowUserToAddRows = False
        Me.dgvstockmateriales.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        Me.dgvstockmateriales.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvstockmateriales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvstockmateriales.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvstockmateriales.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvstockmateriales.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvstockmateriales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvstockmateriales.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvstockmateriales.Location = New System.Drawing.Point(25, 98)
        Me.dgvstockmateriales.Margin = New System.Windows.Forms.Padding(7, 6, 7, 6)
        Me.dgvstockmateriales.Name = "dgvstockmateriales"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvstockmateriales.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvstockmateriales.Size = New System.Drawing.Size(380, 124)
        Me.dgvstockmateriales.TabIndex = 86
        '
        'lblid2
        '
        Me.lblid2.AutoSize = True
        Me.lblid2.Location = New System.Drawing.Point(5, 101)
        Me.lblid2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblid2.Name = "lblid2"
        Me.lblid2.Size = New System.Drawing.Size(24, 18)
        Me.lblid2.TabIndex = 141
        Me.lblid2.Text = "ID"
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(492, 198)
        Me.lbltotal.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(46, 18)
        Me.lbltotal.TabIndex = 140
        Me.lbltotal.Text = "Total"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(492, 108)
        Me.Label8.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(86, 18)
        Me.Label8.TabIndex = 139
        Me.Label8.Text = "Categoría:"
        '
        'lblcate
        '
        Me.lblcate.AutoSize = True
        Me.lblcate.Location = New System.Drawing.Point(579, 109)
        Me.lblcate.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblcate.Name = "lblcate"
        Me.lblcate.Size = New System.Drawing.Size(86, 18)
        Me.lblcate.TabIndex = 138
        Me.lblcate.Text = "Categoría:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(492, 68)
        Me.Label6.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(73, 18)
        Me.Label6.TabIndex = 137
        Me.Label6.Text = "Nombre:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(492, 88)
        Me.Label5.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(103, 18)
        Me.Label5.TabIndex = 136
        Me.Label5.Text = "Descripción:"
        '
        'lbldesc
        '
        Me.lbldesc.AutoSize = True
        Me.lbldesc.Location = New System.Drawing.Point(594, 88)
        Me.lbldesc.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lbldesc.Name = "lbldesc"
        Me.lbldesc.Size = New System.Drawing.Size(98, 18)
        Me.lbldesc.TabIndex = 135
        Me.lbldesc.Text = "Descripción"
        '
        'lblnombre
        '
        Me.lblnombre.AutoSize = True
        Me.lblnombre.Location = New System.Drawing.Point(565, 68)
        Me.lblnombre.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblnombre.Name = "lblnombre"
        Me.lblnombre.Size = New System.Drawing.Size(73, 18)
        Me.lblnombre.TabIndex = 134
        Me.lblnombre.Text = "Nombre:"
        '
        'lblcodigo
        '
        Me.lblcodigo.AutoSize = True
        Me.lblcodigo.Location = New System.Drawing.Point(547, 39)
        Me.lblcodigo.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblcodigo.Name = "lblcodigo"
        Me.lblcodigo.Size = New System.Drawing.Size(24, 18)
        Me.lblcodigo.TabIndex = 133
        Me.lblcodigo.Text = "ID"
        '
        'btnagregar
        '
        Me.btnagregar.BackColor = System.Drawing.Color.Lime
        Me.btnagregar.ForeColor = System.Drawing.Color.Black
        Me.btnagregar.Location = New System.Drawing.Point(550, 224)
        Me.btnagregar.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.btnagregar.Name = "btnagregar"
        Me.btnagregar.Size = New System.Drawing.Size(110, 33)
        Me.btnagregar.TabIndex = 127
        Me.btnagregar.Text = "Agregar"
        Me.btnagregar.UseVisualStyleBackColor = False
        Me.btnagregar.Visible = False
        '
        'lblregistroviejo
        '
        Me.lblregistroviejo.AutoSize = True
        Me.lblregistroviejo.Location = New System.Drawing.Point(623, 128)
        Me.lblregistroviejo.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblregistroviejo.Name = "lblregistroviejo"
        Me.lblregistroviejo.Size = New System.Drawing.Size(74, 18)
        Me.lblregistroviejo.TabIndex = 131
        Me.lblregistroviejo.Text = "Cantidad"
        '
        'blb
        '
        Me.blb.AutoSize = True
        Me.blb.Location = New System.Drawing.Point(492, 127)
        Me.blb.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.blb.Name = "blb"
        Me.blb.Size = New System.Drawing.Size(130, 18)
        Me.blb.TabIndex = 130
        Me.blb.Text = "Cantidad Actual:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(492, 171)
        Me.Label2.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(130, 18)
        Me.Label2.TabIndex = 129
        Me.Label2.Text = "Nuevo Registro:"
        '
        'txtboxagregarstok
        '
        Me.txtboxagregarstok.Location = New System.Drawing.Point(626, 168)
        Me.txtboxagregarstok.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtboxagregarstok.Name = "txtboxagregarstok"
        Me.txtboxagregarstok.Size = New System.Drawing.Size(73, 24)
        Me.txtboxagregarstok.TabIndex = 128
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(365, 59)
        Me.PictureBox2.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(41, 28)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 126
        Me.PictureBox2.TabStop = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(1, 39)
        Me.Label7.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(66, 18)
        Me.Label7.TabIndex = 125
        Me.Label7.Text = "Buscar:"
        '
        'txtboxbuscarstock
        '
        Me.txtboxbuscarstock.Location = New System.Drawing.Point(35, 61)
        Me.txtboxbuscarstock.Margin = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.txtboxbuscarstock.Name = "txtboxbuscarstock"
        Me.txtboxbuscarstock.Size = New System.Drawing.Size(214, 24)
        Me.txtboxbuscarstock.TabIndex = 124
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(936, 19)
        Me.lblFecha.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(54, 18)
        Me.lblFecha.TabIndex = 69
        Me.lblFecha.Text = "Fecha"
        '
        'RadioButtonagregarstock
        '
        Me.RadioButtonagregarstock.AutoSize = True
        Me.RadioButtonagregarstock.Location = New System.Drawing.Point(161, 17)
        Me.RadioButtonagregarstock.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.RadioButtonagregarstock.Name = "RadioButtonagregarstock"
        Me.RadioButtonagregarstock.Size = New System.Drawing.Size(133, 22)
        Me.RadioButtonagregarstock.TabIndex = 67
        Me.RadioButtonagregarstock.TabStop = True
        Me.RadioButtonagregarstock.Text = "Agregar Stock"
        Me.RadioButtonagregarstock.UseVisualStyleBackColor = True
        '
        'RadioButtonagregarmaterial
        '
        Me.RadioButtonagregarmaterial.AutoSize = True
        Me.RadioButtonagregarmaterial.Location = New System.Drawing.Point(76, 17)
        Me.RadioButtonagregarmaterial.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.RadioButtonagregarmaterial.Name = "RadioButtonagregarmaterial"
        Me.RadioButtonagregarmaterial.Size = New System.Drawing.Size(68, 22)
        Me.RadioButtonagregarmaterial.TabIndex = 66
        Me.RadioButtonagregarmaterial.TabStop = True
        Me.RadioButtonagregarmaterial.Text = "Crear"
        Me.RadioButtonagregarmaterial.UseVisualStyleBackColor = True
        '
        'lbltitulo
        '
        Me.lbltitulo.AutoSize = True
        Me.lbltitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitulo.Location = New System.Drawing.Point(551, 13)
        Me.lbltitulo.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lbltitulo.Name = "lbltitulo"
        Me.lbltitulo.Size = New System.Drawing.Size(114, 29)
        Me.lbltitulo.TabIndex = 64
        Me.lbltitulo.Text = "Aluminio"
        '
        'lblidincrementar
        '
        Me.lblidincrementar.AutoSize = True
        Me.lblidincrementar.Location = New System.Drawing.Point(966, 37)
        Me.lblidincrementar.Name = "lblidincrementar"
        Me.lblidincrementar.Size = New System.Drawing.Size(24, 18)
        Me.lblidincrementar.TabIndex = 146
        Me.lblidincrementar.Text = "ID"
        '
        'frmMateriales
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1130, 539)
        Me.Controls.Add(Me.GroupBoxagreardatos)
        Me.Controls.Add(Me.lblidincrementar)
        Me.Controls.Add(Me.GroupBoxagregarmaterial)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.RadioButtonagregarstock)
        Me.Controls.Add(Me.RadioButtonagregarmaterial)
        Me.Controls.Add(Me.lbltitulo)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmMateriales"
        Me.Text = "frmMateriales"
        Me.GroupBoxagregarmaterial.ResumeLayout(False)
        Me.GroupBoxagregarmaterial.PerformLayout()
        CType(Me.dgvMateriales, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxagreardatos.ResumeLayout(False)
        Me.GroupBoxagreardatos.PerformLayout()
        CType(Me.dgvstockmateriales, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents horayfecha As Timer
    Friend WithEvents GroupBoxagregarmaterial As GroupBox
    Friend WithEvents txtboxprecio As TextBox
    Friend WithEvents lblcolor As Label
    Friend WithEvents cmboxcolor As ComboBox
    Friend WithEvents dgvMateriales As DataGridView
    Friend WithEvents txtboxcodigo As TextBox
    Friend WithEvents btnclear As Button
    Friend WithEvents btnregistrar As Button
    Friend WithEvents cantbox As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblbuscardor As Label
    Friend WithEvents txtbox_search As TextBox
    Friend WithEvents lblcategoria As Label
    Friend WithEvents cmboxligue As ComboBox
    Friend WithEvents btnmodificar As Button
    Friend WithEvents lblid As Label
    Friend WithEvents btneliminar As Button
    Friend WithEvents txtboxdesc As TextBox
    Friend WithEvents txtboxnombre As TextBox
    Friend WithEvents btnactualizar As Button
    Friend WithEvents GroupBoxagreardatos As GroupBox
    Friend WithEvents lblcolorstock1 As Label
    Friend WithEvents lblc As Label
    Friend WithEvents dgvstockmateriales As DataGridView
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
    Friend WithEvents RadioButtonagregarstock As RadioButton
    Friend WithEvents RadioButtonagregarmaterial As RadioButton
    Friend WithEvents lbltitulo As Label
    Friend WithEvents lblidincrementar As Label
End Class
