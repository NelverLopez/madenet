<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmtipodevidrios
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
        Dim lblrelacion As System.Windows.Forms.Label
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmtipodevidrios))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lblFecha = New System.Windows.Forms.Label()
        Me.RadioButtonagregarstock = New System.Windows.Forms.RadioButton()
        Me.RadioButtonagregar = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBoxAgregar = New System.Windows.Forms.GroupBox()
        Me.txtboxdesc = New System.Windows.Forms.TextBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.txtboxbuscar = New System.Windows.Forms.TextBox()
        Me.lblcategoria = New System.Windows.Forms.Label()
        Me.cmboxligue = New System.Windows.Forms.ComboBox()
        Me.lblcolor = New System.Windows.Forms.Label()
        Me.cmboxcolor = New System.Windows.Forms.ComboBox()
        Me.dgvvidrios = New System.Windows.Forms.DataGridView()
        Me.txtboxlamina = New System.Windows.Forms.TextBox()
        Me.txtboxcodigo = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.lblid = New System.Windows.Forms.Label()
        Me.btnmodificar = New System.Windows.Forms.Button()
        Me.btnactualizar = New System.Windows.Forms.Button()
        Me.btnregistrar = New System.Windows.Forms.Button()
        Me.txtboxprecio = New System.Windows.Forms.TextBox()
        Me.txtboxtipodevidrio = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.GroupBoxagreardatos = New System.Windows.Forms.GroupBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblstockcolor = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.dgvstocktipovidrio = New System.Windows.Forms.DataGridView()
        Me.lblid2 = New System.Windows.Forms.Label()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblcate = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lbldesc = New System.Windows.Forms.Label()
        Me.lblnombre = New System.Windows.Forms.Label()
        Me.lblcodigo = New System.Windows.Forms.Label()
        Me.btnagregar = New System.Windows.Forms.Button()
        Me.lblregistroviejo = New System.Windows.Forms.Label()
        Me.blb = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.txtboxagregarstok = New System.Windows.Forms.TextBox()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.txtboxbuscarstock = New System.Windows.Forms.TextBox()
        Me.horayfecha = New System.Windows.Forms.Timer(Me.components)
        Me.lblidincrementar = New System.Windows.Forms.Label()
        lblrelacion = New System.Windows.Forms.Label()
        Me.GroupBoxAgregar.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvvidrios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxagreardatos.SuspendLayout()
        CType(Me.dgvstocktipovidrio, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblrelacion
        '
        lblrelacion.AutoSize = True
        lblrelacion.Location = New System.Drawing.Point(297, 50)
        lblrelacion.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        lblrelacion.Name = "lblrelacion"
        lblrelacion.Size = New System.Drawing.Size(103, 18)
        lblrelacion.TabIndex = 130
        lblrelacion.Text = "Descripción:"
        '
        'lblFecha
        '
        Me.lblFecha.AutoSize = True
        Me.lblFecha.Location = New System.Drawing.Point(743, 22)
        Me.lblFecha.Name = "lblFecha"
        Me.lblFecha.Size = New System.Drawing.Size(54, 18)
        Me.lblFecha.TabIndex = 75
        Me.lblFecha.Text = "Fecha"
        '
        'RadioButtonagregarstock
        '
        Me.RadioButtonagregarstock.AutoSize = True
        Me.RadioButtonagregarstock.Location = New System.Drawing.Point(246, 18)
        Me.RadioButtonagregarstock.Name = "RadioButtonagregarstock"
        Me.RadioButtonagregarstock.Size = New System.Drawing.Size(175, 22)
        Me.RadioButtonagregarstock.TabIndex = 73
        Me.RadioButtonagregarstock.TabStop = True
        Me.RadioButtonagregarstock.Text = "Aumentar Inventario"
        Me.RadioButtonagregarstock.UseVisualStyleBackColor = True
        '
        'RadioButtonagregar
        '
        Me.RadioButtonagregar.AutoSize = True
        Me.RadioButtonagregar.Location = New System.Drawing.Point(37, 18)
        Me.RadioButtonagregar.Name = "RadioButtonagregar"
        Me.RadioButtonagregar.Size = New System.Drawing.Size(204, 22)
        Me.RadioButtonagregar.TabIndex = 72
        Me.RadioButtonagregar.TabStop = True
        Me.RadioButtonagregar.Text = "Crear un nuevo registro"
        Me.RadioButtonagregar.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.White
        Me.Label2.Location = New System.Drawing.Point(488, 9)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(95, 29)
        Me.Label2.TabIndex = 70
        Me.Label2.Text = "Vidrios"
        '
        'GroupBoxAgregar
        '
        Me.GroupBoxAgregar.Controls.Add(lblrelacion)
        Me.GroupBoxAgregar.Controls.Add(Me.txtboxdesc)
        Me.GroupBoxAgregar.Controls.Add(Me.PictureBox1)
        Me.GroupBoxAgregar.Controls.Add(Me.txtboxbuscar)
        Me.GroupBoxAgregar.Controls.Add(Me.lblcategoria)
        Me.GroupBoxAgregar.Controls.Add(Me.cmboxligue)
        Me.GroupBoxAgregar.Controls.Add(Me.lblcolor)
        Me.GroupBoxAgregar.Controls.Add(Me.cmboxcolor)
        Me.GroupBoxAgregar.Controls.Add(Me.dgvvidrios)
        Me.GroupBoxAgregar.Controls.Add(Me.txtboxlamina)
        Me.GroupBoxAgregar.Controls.Add(Me.txtboxcodigo)
        Me.GroupBoxAgregar.Controls.Add(Me.Label4)
        Me.GroupBoxAgregar.Controls.Add(Me.Label5)
        Me.GroupBoxAgregar.Controls.Add(Me.btneliminar)
        Me.GroupBoxAgregar.Controls.Add(Me.lblid)
        Me.GroupBoxAgregar.Controls.Add(Me.btnmodificar)
        Me.GroupBoxAgregar.Controls.Add(Me.btnactualizar)
        Me.GroupBoxAgregar.Controls.Add(Me.btnregistrar)
        Me.GroupBoxAgregar.Controls.Add(Me.txtboxprecio)
        Me.GroupBoxAgregar.Controls.Add(Me.txtboxtipodevidrio)
        Me.GroupBoxAgregar.Controls.Add(Me.Label1)
        Me.GroupBoxAgregar.Controls.Add(Me.Label3)
        Me.GroupBoxAgregar.Location = New System.Drawing.Point(36, 63)
        Me.GroupBoxAgregar.Name = "GroupBoxAgregar"
        Me.GroupBoxAgregar.Size = New System.Drawing.Size(744, 543)
        Me.GroupBoxAgregar.TabIndex = 71
        Me.GroupBoxAgregar.TabStop = False
        Me.GroupBoxAgregar.Text = "Crear"
        Me.GroupBoxAgregar.Visible = False
        '
        'txtboxdesc
        '
        Me.txtboxdesc.Location = New System.Drawing.Point(403, 47)
        Me.txtboxdesc.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxdesc.Multiline = True
        Me.txtboxdesc.Name = "txtboxdesc"
        Me.txtboxdesc.Size = New System.Drawing.Size(334, 104)
        Me.txtboxdesc.TabIndex = 6
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(546, 276)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(37, 30)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 128
        Me.PictureBox1.TabStop = False
        '
        'txtboxbuscar
        '
        Me.txtboxbuscar.Location = New System.Drawing.Point(250, 284)
        Me.txtboxbuscar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtboxbuscar.Name = "txtboxbuscar"
        Me.txtboxbuscar.Size = New System.Drawing.Size(290, 24)
        Me.txtboxbuscar.TabIndex = 9
        '
        'lblcategoria
        '
        Me.lblcategoria.AutoSize = True
        Me.lblcategoria.Location = New System.Drawing.Point(1, 137)
        Me.lblcategoria.Name = "lblcategoria"
        Me.lblcategoria.Size = New System.Drawing.Size(149, 18)
        Me.lblcategoria.TabIndex = 91
        Me.lblcategoria.Text = "Agregar Categoría:"
        '
        'cmboxligue
        '
        Me.cmboxligue.FormattingEnabled = True
        Me.cmboxligue.Location = New System.Drawing.Point(149, 134)
        Me.cmboxligue.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmboxligue.Name = "cmboxligue"
        Me.cmboxligue.Size = New System.Drawing.Size(196, 26)
        Me.cmboxligue.TabIndex = 3
        '
        'lblcolor
        '
        Me.lblcolor.AutoSize = True
        Me.lblcolor.Location = New System.Drawing.Point(18, 105)
        Me.lblcolor.Name = "lblcolor"
        Me.lblcolor.Size = New System.Drawing.Size(55, 18)
        Me.lblcolor.TabIndex = 89
        Me.lblcolor.Text = "Color:"
        '
        'cmboxcolor
        '
        Me.cmboxcolor.FormattingEnabled = True
        Me.cmboxcolor.Items.AddRange(New Object() {""})
        Me.cmboxcolor.Location = New System.Drawing.Point(149, 102)
        Me.cmboxcolor.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.cmboxcolor.Name = "cmboxcolor"
        Me.cmboxcolor.Size = New System.Drawing.Size(134, 26)
        Me.cmboxcolor.TabIndex = 2
        '
        'dgvvidrios
        '
        Me.dgvvidrios.AllowUserToAddRows = False
        Me.dgvvidrios.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvvidrios.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvvidrios.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvvidrios.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvvidrios.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvvidrios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvvidrios.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvvidrios.Location = New System.Drawing.Point(126, 314)
        Me.dgvvidrios.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvvidrios.Name = "dgvvidrios"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvvidrios.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvvidrios.Size = New System.Drawing.Size(599, 196)
        Me.dgvvidrios.TabIndex = 87
        '
        'txtboxlamina
        '
        Me.txtboxlamina.Location = New System.Drawing.Point(151, 166)
        Me.txtboxlamina.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxlamina.Name = "txtboxlamina"
        Me.txtboxlamina.Size = New System.Drawing.Size(132, 24)
        Me.txtboxlamina.TabIndex = 4
        '
        'txtboxcodigo
        '
        Me.txtboxcodigo.Location = New System.Drawing.Point(151, 42)
        Me.txtboxcodigo.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxcodigo.Name = "txtboxcodigo"
        Me.txtboxcodigo.Size = New System.Drawing.Size(132, 24)
        Me.txtboxcodigo.TabIndex = 0
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.White
        Me.Label4.Location = New System.Drawing.Point(18, 166)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(102, 18)
        Me.Label4.TabIndex = 58
        Me.Label4.Text = "Lamina  m² :"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.White
        Me.Label5.Location = New System.Drawing.Point(18, 42)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(67, 18)
        Me.Label5.TabIndex = 57
        Me.Label5.Text = "Código:"
        '
        'btneliminar
        '
        Me.btneliminar.BackColor = System.Drawing.Color.Red
        Me.btneliminar.ForeColor = System.Drawing.Color.Black
        Me.btneliminar.Location = New System.Drawing.Point(18, 416)
        Me.btneliminar.Margin = New System.Windows.Forms.Padding(4)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(100, 28)
        Me.btneliminar.TabIndex = 52
        Me.btneliminar.Text = "Eliminar"
        Me.btneliminar.UseVisualStyleBackColor = False
        Me.btneliminar.Visible = False
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(707, 294)
        Me.lblid.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(21, 18)
        Me.lblid.TabIndex = 51
        Me.lblid.Text = "id"
        '
        'btnmodificar
        '
        Me.btnmodificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnmodificar.ForeColor = System.Drawing.Color.Black
        Me.btnmodificar.Location = New System.Drawing.Point(311, 185)
        Me.btnmodificar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnmodificar.Name = "btnmodificar"
        Me.btnmodificar.Size = New System.Drawing.Size(100, 28)
        Me.btnmodificar.TabIndex = 10
        Me.btnmodificar.Text = "Modificar"
        Me.btnmodificar.UseVisualStyleBackColor = False
        Me.btnmodificar.Visible = False
        '
        'btnactualizar
        '
        Me.btnactualizar.BackColor = System.Drawing.Color.Yellow
        Me.btnactualizar.ForeColor = System.Drawing.Color.Black
        Me.btnactualizar.Location = New System.Drawing.Point(18, 358)
        Me.btnactualizar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnactualizar.Name = "btnactualizar"
        Me.btnactualizar.Size = New System.Drawing.Size(100, 28)
        Me.btnactualizar.TabIndex = 8
        Me.btnactualizar.Text = "Actualizar"
        Me.btnactualizar.UseVisualStyleBackColor = False
        '
        'btnregistrar
        '
        Me.btnregistrar.BackColor = System.Drawing.Color.Lime
        Me.btnregistrar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnregistrar.ForeColor = System.Drawing.Color.Black
        Me.btnregistrar.Location = New System.Drawing.Point(494, 170)
        Me.btnregistrar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnregistrar.Name = "btnregistrar"
        Me.btnregistrar.Size = New System.Drawing.Size(100, 28)
        Me.btnregistrar.TabIndex = 7
        Me.btnregistrar.Text = "Agregar"
        Me.btnregistrar.UseVisualStyleBackColor = False
        '
        'txtboxprecio
        '
        Me.txtboxprecio.Location = New System.Drawing.Point(151, 196)
        Me.txtboxprecio.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxprecio.Name = "txtboxprecio"
        Me.txtboxprecio.Size = New System.Drawing.Size(132, 24)
        Me.txtboxprecio.TabIndex = 5
        '
        'txtboxtipodevidrio
        '
        Me.txtboxtipodevidrio.Location = New System.Drawing.Point(151, 72)
        Me.txtboxtipodevidrio.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxtipodevidrio.Name = "txtboxtipodevidrio"
        Me.txtboxtipodevidrio.Size = New System.Drawing.Size(132, 24)
        Me.txtboxtipodevidrio.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(18, 196)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(62, 18)
        Me.Label1.TabIndex = 45
        Me.Label1.Text = "Precio:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.White
        Me.Label3.Location = New System.Drawing.Point(18, 72)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(115, 18)
        Me.Label3.TabIndex = 44
        Me.Label3.Text = "Tipo de vidrio:"
        '
        'GroupBoxagreardatos
        '
        Me.GroupBoxagreardatos.Controls.Add(Me.Label13)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblstockcolor)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label11)
        Me.GroupBoxagreardatos.Controls.Add(Me.dgvstocktipovidrio)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblid2)
        Me.GroupBoxagreardatos.Controls.Add(Me.lbltotal)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label8)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblcate)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label6)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label7)
        Me.GroupBoxagreardatos.Controls.Add(Me.lbldesc)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblnombre)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblcodigo)
        Me.GroupBoxagreardatos.Controls.Add(Me.btnagregar)
        Me.GroupBoxagreardatos.Controls.Add(Me.lblregistroviejo)
        Me.GroupBoxagreardatos.Controls.Add(Me.blb)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label9)
        Me.GroupBoxagreardatos.Controls.Add(Me.txtboxagregarstok)
        Me.GroupBoxagreardatos.Controls.Add(Me.PictureBox2)
        Me.GroupBoxagreardatos.Controls.Add(Me.Label10)
        Me.GroupBoxagreardatos.Controls.Add(Me.txtboxbuscarstock)
        Me.GroupBoxagreardatos.Location = New System.Drawing.Point(49, 46)
        Me.GroupBoxagreardatos.Name = "GroupBoxagreardatos"
        Me.GroupBoxagreardatos.Size = New System.Drawing.Size(871, 309)
        Me.GroupBoxagreardatos.TabIndex = 74
        Me.GroupBoxagreardatos.TabStop = False
        Me.GroupBoxagreardatos.Text = "Agregar stock"
        Me.GroupBoxagreardatos.Visible = False
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(453, 56)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(67, 18)
        Me.Label13.TabIndex = 146
        Me.Label13.Text = "Código:"
        '
        'lblstockcolor
        '
        Me.lblstockcolor.AutoSize = True
        Me.lblstockcolor.Location = New System.Drawing.Point(526, 159)
        Me.lblstockcolor.Name = "lblstockcolor"
        Me.lblstockcolor.Size = New System.Drawing.Size(55, 18)
        Me.lblstockcolor.TabIndex = 143
        Me.lblstockcolor.Text = "Color:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(470, 158)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(55, 18)
        Me.Label11.TabIndex = 142
        Me.Label11.Text = "Color:"
        '
        'dgvstocktipovidrio
        '
        Me.dgvstocktipovidrio.AllowUserToAddRows = False
        Me.dgvstocktipovidrio.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        Me.dgvstocktipovidrio.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvstocktipovidrio.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvstocktipovidrio.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvstocktipovidrio.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvstocktipovidrio.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvstocktipovidrio.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvstocktipovidrio.Location = New System.Drawing.Point(32, 110)
        Me.dgvstocktipovidrio.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvstocktipovidrio.Name = "dgvstocktipovidrio"
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvstocktipovidrio.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvstocktipovidrio.Size = New System.Drawing.Size(359, 139)
        Me.dgvstocktipovidrio.TabIndex = 71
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
        Me.lbltotal.Location = New System.Drawing.Point(474, 206)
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
        Me.lblcate.Location = New System.Drawing.Point(530, 117)
        Me.lblcate.Name = "lblcate"
        Me.lblcate.Size = New System.Drawing.Size(86, 18)
        Me.lblcate.TabIndex = 138
        Me.lblcate.Text = "Categoría:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(453, 74)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(73, 18)
        Me.Label6.TabIndex = 137
        Me.Label6.Text = "Nombre:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(430, 95)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(103, 18)
        Me.Label7.TabIndex = 136
        Me.Label7.Text = "Descripción:"
        '
        'lbldesc
        '
        Me.lbldesc.AutoSize = True
        Me.lbldesc.Location = New System.Drawing.Point(531, 95)
        Me.lbldesc.Name = "lbldesc"
        Me.lbldesc.Size = New System.Drawing.Size(98, 18)
        Me.lbldesc.TabIndex = 135
        Me.lbldesc.Text = "Descripción"
        '
        'lblnombre
        '
        Me.lblnombre.AutoSize = True
        Me.lblnombre.Location = New System.Drawing.Point(526, 74)
        Me.lblnombre.Name = "lblnombre"
        Me.lblnombre.Size = New System.Drawing.Size(73, 18)
        Me.lblnombre.TabIndex = 134
        Me.lblnombre.Text = "Nombre:"
        '
        'lblcodigo
        '
        Me.lblcodigo.AutoSize = True
        Me.lblcodigo.Location = New System.Drawing.Point(520, 56)
        Me.lblcodigo.Name = "lblcodigo"
        Me.lblcodigo.Size = New System.Drawing.Size(24, 18)
        Me.lblcodigo.TabIndex = 133
        Me.lblcodigo.Text = "ID"
        '
        'btnagregar
        '
        Me.btnagregar.BackColor = System.Drawing.Color.Lime
        Me.btnagregar.ForeColor = System.Drawing.Color.Black
        Me.btnagregar.Location = New System.Drawing.Point(473, 237)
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
        Me.lblregistroviejo.Location = New System.Drawing.Point(538, 137)
        Me.lblregistroviejo.Name = "lblregistroviejo"
        Me.lblregistroviejo.Size = New System.Drawing.Size(74, 18)
        Me.lblregistroviejo.TabIndex = 131
        Me.lblregistroviejo.Text = "Cantidad"
        '
        'blb
        '
        Me.blb.AutoSize = True
        Me.blb.Location = New System.Drawing.Point(408, 137)
        Me.blb.Name = "blb"
        Me.blb.Size = New System.Drawing.Size(130, 18)
        Me.blb.TabIndex = 130
        Me.blb.Text = "Cantidad Actual:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(408, 179)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(130, 18)
        Me.Label9.TabIndex = 129
        Me.Label9.Text = "Nuevo Registro:"
        '
        'txtboxagregarstok
        '
        Me.txtboxagregarstok.Location = New System.Drawing.Point(540, 179)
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
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(1, 42)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(66, 18)
        Me.Label10.TabIndex = 125
        Me.Label10.Text = "Buscar:"
        '
        'txtboxbuscarstock
        '
        Me.txtboxbuscarstock.Location = New System.Drawing.Point(32, 66)
        Me.txtboxbuscarstock.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtboxbuscarstock.Name = "txtboxbuscarstock"
        Me.txtboxbuscarstock.Size = New System.Drawing.Size(290, 24)
        Me.txtboxbuscarstock.TabIndex = 124
        '
        'horayfecha
        '
        Me.horayfecha.Enabled = True
        '
        'lblidincrementar
        '
        Me.lblidincrementar.AutoSize = True
        Me.lblidincrementar.Location = New System.Drawing.Point(803, 36)
        Me.lblidincrementar.Name = "lblidincrementar"
        Me.lblidincrementar.Size = New System.Drawing.Size(24, 18)
        Me.lblidincrementar.TabIndex = 145
        Me.lblidincrementar.Text = "ID"
        '
        'frmtipodevidrios
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(923, 642)
        Me.Controls.Add(Me.GroupBoxagreardatos)
        Me.Controls.Add(Me.lblidincrementar)
        Me.Controls.Add(Me.lblFecha)
        Me.Controls.Add(Me.RadioButtonagregarstock)
        Me.Controls.Add(Me.RadioButtonagregar)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.GroupBoxAgregar)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmtipodevidrios"
        Me.Text = "frmtipodevidrios"
        Me.GroupBoxAgregar.ResumeLayout(False)
        Me.GroupBoxAgregar.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvvidrios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxagreardatos.ResumeLayout(False)
        Me.GroupBoxagreardatos.PerformLayout()
        CType(Me.dgvstocktipovidrio, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblFecha As Label
    Friend WithEvents RadioButtonagregarstock As RadioButton
    Friend WithEvents RadioButtonagregar As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBoxAgregar As GroupBox
    Friend WithEvents txtboxdesc As TextBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtboxbuscar As TextBox
    Friend WithEvents lblcategoria As Label
    Friend WithEvents cmboxligue As ComboBox
    Friend WithEvents lblcolor As Label
    Friend WithEvents cmboxcolor As ComboBox
    Friend WithEvents dgvvidrios As DataGridView
    Friend WithEvents txtboxlamina As TextBox
    Friend WithEvents txtboxcodigo As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btneliminar As Button
    Friend WithEvents lblid As Label
    Friend WithEvents btnmodificar As Button
    Friend WithEvents btnactualizar As Button
    Friend WithEvents btnregistrar As Button
    Friend WithEvents txtboxprecio As TextBox
    Friend WithEvents txtboxtipodevidrio As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBoxagreardatos As GroupBox
    Friend WithEvents Label13 As Label
    Friend WithEvents lblstockcolor As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents dgvstocktipovidrio As DataGridView
    Friend WithEvents lblid2 As Label
    Friend WithEvents lbltotal As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblcate As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lbldesc As Label
    Friend WithEvents lblnombre As Label
    Friend WithEvents lblcodigo As Label
    Friend WithEvents btnagregar As Button
    Friend WithEvents lblregistroviejo As Label
    Friend WithEvents blb As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents txtboxagregarstok As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents txtboxbuscarstock As TextBox
    Friend WithEvents horayfecha As Timer
    Friend WithEvents lblidincrementar As Label
End Class
