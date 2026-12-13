<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmreporteAluminio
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.lbltitulo = New System.Windows.Forms.Label()
        Me.btnborrar = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtboxnota = New System.Windows.Forms.TextBox()
        Me.RadioButtonTodo = New System.Windows.Forms.RadioButton()
        Me.dgvMaterialesfecha = New System.Windows.Forms.DataGridView()
        Me.GroupBoxfechareporte = New System.Windows.Forms.GroupBox()
        Me.lblfechafinal2 = New System.Windows.Forms.Label()
        Me.lbldescripcion2 = New System.Windows.Forms.Label()
        Me.lblfechainicial = New System.Windows.Forms.Label()
        Me.lbldescripcion1 = New System.Windows.Forms.Label()
        Me.lblfechafinal = New System.Windows.Forms.Label()
        Me.DateTimePickerFechaFin = New System.Windows.Forms.DateTimePicker()
        Me.lblfechainicio = New System.Windows.Forms.Label()
        Me.btnbuscaraluminio = New System.Windows.Forms.Button()
        Me.DateTimePickerFechaInicio = New System.Windows.Forms.DateTimePicker()
        Me.RadioButtonbusquedaseleccion = New System.Windows.Forms.RadioButton()
        Me.RadioButtonPorFecha = New System.Windows.Forms.RadioButton()
        Me.lblfechahoy = New System.Windows.Forms.Label()
        Me.lblnumeroreporte = New System.Windows.Forms.Label()
        Me.btnGenrarPdf = New System.Windows.Forms.Button()
        Me.dgvreporte = New System.Windows.Forms.DataGridView()
        Me.numreporte = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Nombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Color = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Stock = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Precio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Relacion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Fecha_actualizacion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Fechareporte = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.horayfecha = New System.Windows.Forms.Timer(Me.components)
        CType(Me.dgvMaterialesfecha, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxfechareporte.SuspendLayout()
        CType(Me.dgvreporte, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lbltitulo
        '
        Me.lbltitulo.AutoSize = True
        Me.lbltitulo.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltitulo.Location = New System.Drawing.Point(421, 22)
        Me.lbltitulo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltitulo.Name = "lbltitulo"
        Me.lbltitulo.Size = New System.Drawing.Size(102, 25)
        Me.lbltitulo.TabIndex = 119
        Me.lbltitulo.Text = "Aluminio"
        '
        'btnborrar
        '
        Me.btnborrar.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnborrar.Location = New System.Drawing.Point(776, 404)
        Me.btnborrar.Name = "btnborrar"
        Me.btnborrar.Size = New System.Drawing.Size(145, 48)
        Me.btnborrar.TabIndex = 118
        Me.btnborrar.Text = "Borrar"
        Me.btnborrar.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(72, 445)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(49, 18)
        Me.Label1.TabIndex = 117
        Me.Label1.Text = "Nota:"
        Me.Label1.Visible = False
        '
        'txtboxnota
        '
        Me.txtboxnota.Location = New System.Drawing.Point(95, 467)
        Me.txtboxnota.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtboxnota.Multiline = True
        Me.txtboxnota.Name = "txtboxnota"
        Me.txtboxnota.Size = New System.Drawing.Size(414, 120)
        Me.txtboxnota.TabIndex = 116
        '
        'RadioButtonTodo
        '
        Me.RadioButtonTodo.AutoSize = True
        Me.RadioButtonTodo.Location = New System.Drawing.Point(499, 55)
        Me.RadioButtonTodo.Name = "RadioButtonTodo"
        Me.RadioButtonTodo.Size = New System.Drawing.Size(123, 22)
        Me.RadioButtonTodo.TabIndex = 115
        Me.RadioButtonTodo.TabStop = True
        Me.RadioButtonTodo.Text = "Buscar Todo"
        Me.RadioButtonTodo.UseVisualStyleBackColor = True
        '
        'dgvMaterialesfecha
        '
        Me.dgvMaterialesfecha.AllowUserToAddRows = False
        Me.dgvMaterialesfecha.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvMaterialesfecha.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvMaterialesfecha.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvMaterialesfecha.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvMaterialesfecha.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvMaterialesfecha.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvMaterialesfecha.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvMaterialesfecha.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvMaterialesfecha.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvMaterialesfecha.Location = New System.Drawing.Point(138, 223)
        Me.dgvMaterialesfecha.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvMaterialesfecha.Name = "dgvMaterialesfecha"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvMaterialesfecha.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvMaterialesfecha.Size = New System.Drawing.Size(631, 214)
        Me.dgvMaterialesfecha.TabIndex = 114
        '
        'GroupBoxfechareporte
        '
        Me.GroupBoxfechareporte.Controls.Add(Me.lblfechafinal2)
        Me.GroupBoxfechareporte.Controls.Add(Me.lbldescripcion2)
        Me.GroupBoxfechareporte.Controls.Add(Me.lblfechainicial)
        Me.GroupBoxfechareporte.Controls.Add(Me.lbldescripcion1)
        Me.GroupBoxfechareporte.Location = New System.Drawing.Point(54, 159)
        Me.GroupBoxfechareporte.Name = "GroupBoxfechareporte"
        Me.GroupBoxfechareporte.Size = New System.Drawing.Size(439, 64)
        Me.GroupBoxfechareporte.TabIndex = 113
        Me.GroupBoxfechareporte.TabStop = False
        Me.GroupBoxfechareporte.Text = "Reporte Fechas"
        Me.GroupBoxfechareporte.Visible = False
        '
        'lblfechafinal2
        '
        Me.lblfechafinal2.AutoSize = True
        Me.lblfechafinal2.Location = New System.Drawing.Point(265, 29)
        Me.lblfechafinal2.Name = "lblfechafinal2"
        Me.lblfechafinal2.Size = New System.Drawing.Size(49, 18)
        Me.lblfechafinal2.TabIndex = 96
        Me.lblfechafinal2.Text = "fecha"
        '
        'lbldescripcion2
        '
        Me.lbldescripcion2.AutoSize = True
        Me.lbldescripcion2.Location = New System.Drawing.Point(207, 29)
        Me.lbldescripcion2.Name = "lbldescripcion2"
        Me.lbldescripcion2.Size = New System.Drawing.Size(57, 18)
        Me.lbldescripcion2.TabIndex = 95
        Me.lbldescripcion2.Text = "Hasta:"
        '
        'lblfechainicial
        '
        Me.lblfechainicial.AutoSize = True
        Me.lblfechainicial.Location = New System.Drawing.Point(119, 29)
        Me.lblfechainicial.Name = "lblfechainicial"
        Me.lblfechainicial.Size = New System.Drawing.Size(49, 18)
        Me.lblfechainicial.TabIndex = 94
        Me.lblfechainicial.Text = "fecha"
        '
        'lbldescripcion1
        '
        Me.lbldescripcion1.AutoSize = True
        Me.lbldescripcion1.Location = New System.Drawing.Point(18, 29)
        Me.lbldescripcion1.Name = "lbldescripcion1"
        Me.lbldescripcion1.Size = New System.Drawing.Size(95, 18)
        Me.lbldescripcion1.TabIndex = 93
        Me.lbldescripcion1.Text = "Reporte va:"
        '
        'lblfechafinal
        '
        Me.lblfechafinal.AutoSize = True
        Me.lblfechafinal.Location = New System.Drawing.Point(211, 110)
        Me.lblfechafinal.Name = "lblfechafinal"
        Me.lblfechafinal.Size = New System.Drawing.Size(87, 18)
        Me.lblfechafinal.TabIndex = 112
        Me.lblfechafinal.Text = "Fecha Fin:"
        Me.lblfechafinal.Visible = False
        '
        'DateTimePickerFechaFin
        '
        Me.DateTimePickerFechaFin.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePickerFechaFin.Location = New System.Drawing.Point(232, 129)
        Me.DateTimePickerFechaFin.Name = "DateTimePickerFechaFin"
        Me.DateTimePickerFechaFin.Size = New System.Drawing.Size(125, 24)
        Me.DateTimePickerFechaFin.TabIndex = 111
        Me.DateTimePickerFechaFin.Value = New Date(2022, 6, 20, 0, 0, 0, 0)
        Me.DateTimePickerFechaFin.Visible = False
        '
        'lblfechainicio
        '
        Me.lblfechainicio.AutoSize = True
        Me.lblfechainicio.Location = New System.Drawing.Point(50, 110)
        Me.lblfechainicio.Name = "lblfechainicio"
        Me.lblfechainicio.Size = New System.Drawing.Size(104, 18)
        Me.lblfechainicio.TabIndex = 110
        Me.lblfechainicio.Text = "Fecha Inicio:"
        Me.lblfechainicio.Visible = False
        '
        'btnbuscaraluminio
        '
        Me.btnbuscaraluminio.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.btnbuscaraluminio.Location = New System.Drawing.Point(402, 105)
        Me.btnbuscaraluminio.Name = "btnbuscaraluminio"
        Me.btnbuscaraluminio.Size = New System.Drawing.Size(204, 48)
        Me.btnbuscaraluminio.TabIndex = 105
        Me.btnbuscaraluminio.Text = "Buscar Aluminio"
        Me.btnbuscaraluminio.UseVisualStyleBackColor = False
        Me.btnbuscaraluminio.Visible = False
        '
        'DateTimePickerFechaInicio
        '
        Me.DateTimePickerFechaInicio.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DateTimePickerFechaInicio.Location = New System.Drawing.Point(53, 129)
        Me.DateTimePickerFechaInicio.Name = "DateTimePickerFechaInicio"
        Me.DateTimePickerFechaInicio.Size = New System.Drawing.Size(126, 24)
        Me.DateTimePickerFechaInicio.TabIndex = 109
        Me.DateTimePickerFechaInicio.Value = New Date(2022, 6, 20, 0, 0, 0, 0)
        Me.DateTimePickerFechaInicio.Visible = False
        '
        'RadioButtonbusquedaseleccion
        '
        Me.RadioButtonbusquedaseleccion.AutoSize = True
        Me.RadioButtonbusquedaseleccion.Location = New System.Drawing.Point(286, 55)
        Me.RadioButtonbusquedaseleccion.Name = "RadioButtonbusquedaseleccion"
        Me.RadioButtonbusquedaseleccion.Size = New System.Drawing.Size(207, 22)
        Me.RadioButtonbusquedaseleccion.TabIndex = 108
        Me.RadioButtonbusquedaseleccion.TabStop = True
        Me.RadioButtonbusquedaseleccion.Text = "Busqueda Por Seleccón"
        Me.RadioButtonbusquedaseleccion.UseVisualStyleBackColor = True
        '
        'RadioButtonPorFecha
        '
        Me.RadioButtonPorFecha.AutoSize = True
        Me.RadioButtonPorFecha.Location = New System.Drawing.Point(78, 55)
        Me.RadioButtonPorFecha.Name = "RadioButtonPorFecha"
        Me.RadioButtonPorFecha.Size = New System.Drawing.Size(183, 22)
        Me.RadioButtonPorFecha.TabIndex = 107
        Me.RadioButtonPorFecha.TabStop = True
        Me.RadioButtonPorFecha.Text = "Busqueda Por Fecha"
        Me.RadioButtonPorFecha.UseVisualStyleBackColor = True
        '
        'lblfechahoy
        '
        Me.lblfechahoy.AutoSize = True
        Me.lblfechahoy.Location = New System.Drawing.Point(799, 31)
        Me.lblfechahoy.Name = "lblfechahoy"
        Me.lblfechahoy.Size = New System.Drawing.Size(54, 18)
        Me.lblfechahoy.TabIndex = 106
        Me.lblfechahoy.Text = "Fecha"
        '
        'lblnumeroreporte
        '
        Me.lblnumeroreporte.AutoSize = True
        Me.lblnumeroreporte.Location = New System.Drawing.Point(625, 86)
        Me.lblnumeroreporte.Name = "lblnumeroreporte"
        Me.lblnumeroreporte.Size = New System.Drawing.Size(133, 18)
        Me.lblnumeroreporte.TabIndex = 104
        Me.lblnumeroreporte.Text = "Reporte Numero"
        '
        'btnGenrarPdf
        '
        Me.btnGenrarPdf.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnGenrarPdf.Location = New System.Drawing.Point(527, 509)
        Me.btnGenrarPdf.Name = "btnGenrarPdf"
        Me.btnGenrarPdf.Size = New System.Drawing.Size(204, 48)
        Me.btnGenrarPdf.TabIndex = 103
        Me.btnGenrarPdf.Text = "Generar Reporte"
        Me.btnGenrarPdf.UseVisualStyleBackColor = False
        '
        'dgvreporte
        '
        Me.dgvreporte.AllowUserToAddRows = False
        Me.dgvreporte.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        Me.dgvreporte.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvreporte.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvreporte.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvreporte.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvreporte.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvreporte.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvreporte.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.numreporte, Me.Codigo, Me.Nombre, Me.Color, Me.Stock, Me.Precio, Me.Relacion, Me.Fecha_actualizacion, Me.Fechareporte})
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvreporte.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvreporte.Location = New System.Drawing.Point(75, 230)
        Me.dgvreporte.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvreporte.Name = "dgvreporte"
        Me.dgvreporte.ReadOnly = True
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvreporte.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvreporte.Size = New System.Drawing.Size(846, 167)
        Me.dgvreporte.TabIndex = 102
        Me.dgvreporte.Visible = False
        '
        'numreporte
        '
        Me.numreporte.HeaderText = "Numero de Reporte"
        Me.numreporte.Name = "numreporte"
        Me.numreporte.ReadOnly = True
        '
        'Codigo
        '
        Me.Codigo.HeaderText = "Código"
        Me.Codigo.Name = "Codigo"
        Me.Codigo.ReadOnly = True
        '
        'Nombre
        '
        Me.Nombre.HeaderText = "Nombre"
        Me.Nombre.Name = "Nombre"
        Me.Nombre.ReadOnly = True
        '
        'Color
        '
        Me.Color.HeaderText = "Color"
        Me.Color.Name = "Color"
        Me.Color.ReadOnly = True
        '
        'Stock
        '
        Me.Stock.HeaderText = "Stock"
        Me.Stock.Name = "Stock"
        Me.Stock.ReadOnly = True
        '
        'Precio
        '
        Me.Precio.HeaderText = "Precio"
        Me.Precio.Name = "Precio"
        Me.Precio.ReadOnly = True
        '
        'Relacion
        '
        Me.Relacion.HeaderText = "Relación"
        Me.Relacion.Name = "Relacion"
        Me.Relacion.ReadOnly = True
        '
        'Fecha_actualizacion
        '
        Me.Fecha_actualizacion.HeaderText = "Fecha de Actualización"
        Me.Fecha_actualizacion.Name = "Fecha_actualizacion"
        Me.Fecha_actualizacion.ReadOnly = True
        '
        'Fechareporte
        '
        Me.Fechareporte.HeaderText = "Fecha Reporte"
        Me.Fechareporte.Name = "Fechareporte"
        Me.Fechareporte.ReadOnly = True
        '
        'horayfecha
        '
        Me.horayfecha.Enabled = True
        '
        'frmreporteAluminio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(989, 639)
        Me.Controls.Add(Me.lbltitulo)
        Me.Controls.Add(Me.btnborrar)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtboxnota)
        Me.Controls.Add(Me.RadioButtonTodo)
        Me.Controls.Add(Me.dgvMaterialesfecha)
        Me.Controls.Add(Me.GroupBoxfechareporte)
        Me.Controls.Add(Me.lblfechafinal)
        Me.Controls.Add(Me.DateTimePickerFechaFin)
        Me.Controls.Add(Me.lblfechainicio)
        Me.Controls.Add(Me.btnbuscaraluminio)
        Me.Controls.Add(Me.DateTimePickerFechaInicio)
        Me.Controls.Add(Me.RadioButtonbusquedaseleccion)
        Me.Controls.Add(Me.RadioButtonPorFecha)
        Me.Controls.Add(Me.lblfechahoy)
        Me.Controls.Add(Me.lblnumeroreporte)
        Me.Controls.Add(Me.btnGenrarPdf)
        Me.Controls.Add(Me.dgvreporte)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmreporteAluminio"
        Me.Text = "frmreporteAluminio"
        CType(Me.dgvMaterialesfecha, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxfechareporte.ResumeLayout(False)
        Me.GroupBoxfechareporte.PerformLayout()
        CType(Me.dgvreporte, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lbltitulo As Label
    Friend WithEvents btnborrar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtboxnota As TextBox
    Friend WithEvents RadioButtonTodo As RadioButton
    Friend WithEvents dgvMaterialesfecha As DataGridView
    Friend WithEvents GroupBoxfechareporte As GroupBox
    Friend WithEvents lblfechafinal2 As Label
    Friend WithEvents lbldescripcion2 As Label
    Friend WithEvents lblfechainicial As Label
    Friend WithEvents lbldescripcion1 As Label
    Friend WithEvents lblfechafinal As Label
    Friend WithEvents DateTimePickerFechaFin As DateTimePicker
    Friend WithEvents lblfechainicio As Label
    Friend WithEvents btnbuscaraluminio As Button
    Friend WithEvents DateTimePickerFechaInicio As DateTimePicker
    Friend WithEvents RadioButtonbusquedaseleccion As RadioButton
    Friend WithEvents RadioButtonPorFecha As RadioButton
    Friend WithEvents lblfechahoy As Label
    Friend WithEvents lblnumeroreporte As Label
    Friend WithEvents btnGenrarPdf As Button
    Friend WithEvents dgvreporte As DataGridView
    Friend WithEvents numreporte As DataGridViewTextBoxColumn
    Friend WithEvents Codigo As DataGridViewTextBoxColumn
    Friend WithEvents Nombre As DataGridViewTextBoxColumn
    Friend WithEvents Color As DataGridViewTextBoxColumn
    Friend WithEvents Stock As DataGridViewTextBoxColumn
    Friend WithEvents Precio As DataGridViewTextBoxColumn
    Friend WithEvents Relacion As DataGridViewTextBoxColumn
    Friend WithEvents Fecha_actualizacion As DataGridViewTextBoxColumn
    Friend WithEvents Fechareporte As DataGridViewTextBoxColumn
    Friend WithEvents horayfecha As Timer
End Class
