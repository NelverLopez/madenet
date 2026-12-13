<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmcotizar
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
        Me.GroupBoxTiempo = New System.Windows.Forms.GroupBox()
        Me.lblhoranow = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lbldatenow = New System.Windows.Forms.Label()
        Me.lblfecha = New System.Windows.Forms.Label()
        Me.GroupBoxLineascondesglose = New System.Windows.Forms.GroupBox()
        Me.btnfacturar = New System.Windows.Forms.Button()
        Me.GroupBoxdatosdelacotizacion = New System.Windows.Forms.GroupBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.txtboxiva = New System.Windows.Forms.TextBox()
        Me.txtboxdescuento = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.cmbselecionestadodelacotizacion = New System.Windows.Forms.ComboBox()
        Me.ButtonCalcular = New System.Windows.Forms.Button()
        Me.dgvlineas = New System.Windows.Forms.DataGridView()
        Me.ProductosServicios = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Cantidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Precio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.btnreset = New System.Windows.Forms.Button()
        Me.lbltotal = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.lblIVA = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.lbldescuento = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.lblsubtotal = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.GroupBoxdatoscliente = New System.Windows.Forms.GroupBox()
        Me.lblnumbertel = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lbltipocedula = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lbldireccion = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblnumbercel = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblemail = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.lblnumberid = New System.Windows.Forms.Label()
        Me.lblshowid = New System.Windows.Forms.Label()
        Me.lblnameclient = New System.Windows.Forms.Label()
        Me.lblshownameclient = New System.Windows.Forms.Label()
        Me.btnrealizarcotizacion = New System.Windows.Forms.Button()
        Me.btnbuscarcliente = New System.Windows.Forms.Button()
        Me.lblnumerocotizador = New System.Windows.Forms.Label()
        Me.lblnamenumcotizador = New System.Windows.Forms.Label()
        Me.horayfecha = New System.Windows.Forms.Timer(Me.components)
        Me.GroupBoxTiempo.SuspendLayout()
        Me.GroupBoxLineascondesglose.SuspendLayout()
        Me.GroupBoxdatosdelacotizacion.SuspendLayout()
        CType(Me.dgvlineas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxdatoscliente.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBoxTiempo
        '
        Me.GroupBoxTiempo.Controls.Add(Me.lblhoranow)
        Me.GroupBoxTiempo.Controls.Add(Me.Label1)
        Me.GroupBoxTiempo.Controls.Add(Me.lbldatenow)
        Me.GroupBoxTiempo.Controls.Add(Me.lblfecha)
        Me.GroupBoxTiempo.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBoxTiempo.Location = New System.Drawing.Point(705, 12)
        Me.GroupBoxTiempo.Name = "GroupBoxTiempo"
        Me.GroupBoxTiempo.Size = New System.Drawing.Size(289, 99)
        Me.GroupBoxTiempo.TabIndex = 68
        Me.GroupBoxTiempo.TabStop = False
        Me.GroupBoxTiempo.Text = "Datos"
        '
        'lblhoranow
        '
        Me.lblhoranow.AutoSize = True
        Me.lblhoranow.Location = New System.Drawing.Point(80, 58)
        Me.lblhoranow.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblhoranow.Name = "lblhoranow"
        Me.lblhoranow.Size = New System.Drawing.Size(99, 20)
        Me.lblhoranow.TabIndex = 28
        Me.lblhoranow.Text = "dd/mm/yyyy"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(27, 58)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(53, 20)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "Hora:"
        '
        'lbldatenow
        '
        Me.lbldatenow.AutoSize = True
        Me.lbldatenow.Location = New System.Drawing.Point(174, 28)
        Me.lbldatenow.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbldatenow.Name = "lbldatenow"
        Me.lbldatenow.Size = New System.Drawing.Size(99, 20)
        Me.lbldatenow.TabIndex = 26
        Me.lbldatenow.Text = "dd/mm/yyyy"
        '
        'lblfecha
        '
        Me.lblfecha.AutoSize = True
        Me.lblfecha.Location = New System.Drawing.Point(26, 28)
        Me.lblfecha.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblfecha.Name = "lblfecha"
        Me.lblfecha.Size = New System.Drawing.Size(153, 20)
        Me.lblfecha.TabIndex = 25
        Me.lblfecha.Text = "Fecha Cotización:"
        '
        'GroupBoxLineascondesglose
        '
        Me.GroupBoxLineascondesglose.Controls.Add(Me.btnfacturar)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.GroupBoxdatosdelacotizacion)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.ButtonCalcular)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.dgvlineas)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.btnreset)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.lbltotal)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.Label16)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.lblIVA)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.Label14)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.lbldescuento)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.Label12)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.lblsubtotal)
        Me.GroupBoxLineascondesglose.Controls.Add(Me.Label11)
        Me.GroupBoxLineascondesglose.Location = New System.Drawing.Point(29, 280)
        Me.GroupBoxLineascondesglose.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBoxLineascondesglose.Name = "GroupBoxLineascondesglose"
        Me.GroupBoxLineascondesglose.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBoxLineascondesglose.Size = New System.Drawing.Size(905, 398)
        Me.GroupBoxLineascondesglose.TabIndex = 67
        Me.GroupBoxLineascondesglose.TabStop = False
        Me.GroupBoxLineascondesglose.Visible = False
        '
        'btnfacturar
        '
        Me.btnfacturar.BackColor = System.Drawing.Color.Green
        Me.btnfacturar.ForeColor = System.Drawing.Color.White
        Me.btnfacturar.Location = New System.Drawing.Point(355, 354)
        Me.btnfacturar.Margin = New System.Windows.Forms.Padding(4)
        Me.btnfacturar.Name = "btnfacturar"
        Me.btnfacturar.Size = New System.Drawing.Size(184, 36)
        Me.btnfacturar.TabIndex = 62
        Me.btnfacturar.Text = "Realizar Factura"
        Me.btnfacturar.UseVisualStyleBackColor = False
        '
        'GroupBoxdatosdelacotizacion
        '
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.Label20)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.Label19)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.txtboxiva)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.txtboxdescuento)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.Label17)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.Label13)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.Label7)
        Me.GroupBoxdatosdelacotizacion.Controls.Add(Me.cmbselecionestadodelacotizacion)
        Me.GroupBoxdatosdelacotizacion.Location = New System.Drawing.Point(486, 93)
        Me.GroupBoxdatosdelacotizacion.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBoxdatosdelacotizacion.Name = "GroupBoxdatosdelacotizacion"
        Me.GroupBoxdatosdelacotizacion.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBoxdatosdelacotizacion.Size = New System.Drawing.Size(405, 123)
        Me.GroupBoxdatosdelacotizacion.TabIndex = 61
        Me.GroupBoxdatosdelacotizacion.TabStop = False
        Me.GroupBoxdatosdelacotizacion.Text = "Datos de la cotización"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(168, 87)
        Me.Label20.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(20, 16)
        Me.Label20.TabIndex = 66
        Me.Label20.Text = "%"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(168, 53)
        Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(20, 16)
        Me.Label19.TabIndex = 62
        Me.Label19.Text = "%"
        '
        'txtboxiva
        '
        Me.txtboxiva.Location = New System.Drawing.Point(105, 84)
        Me.txtboxiva.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxiva.Name = "txtboxiva"
        Me.txtboxiva.Size = New System.Drawing.Size(52, 24)
        Me.txtboxiva.TabIndex = 65
        '
        'txtboxdescuento
        '
        Me.txtboxdescuento.Location = New System.Drawing.Point(105, 53)
        Me.txtboxdescuento.Margin = New System.Windows.Forms.Padding(4)
        Me.txtboxdescuento.Name = "txtboxdescuento"
        Me.txtboxdescuento.Size = New System.Drawing.Size(52, 24)
        Me.txtboxdescuento.TabIndex = 64
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Location = New System.Drawing.Point(42, 87)
        Me.Label17.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(32, 18)
        Me.Label17.TabIndex = 59
        Me.Label17.Text = "IVA"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(8, 57)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(89, 18)
        Me.Label13.TabIndex = 58
        Me.Label13.Text = "Descuento"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(8, 27)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(137, 18)
        Me.Label7.TabIndex = 57
        Me.Label7.Text = "Metodo de Pago:"
        '
        'cmbselecionestadodelacotizacion
        '
        Me.cmbselecionestadodelacotizacion.FormattingEnabled = True
        Me.cmbselecionestadodelacotizacion.Items.AddRange(New Object() {"Efectivo", "Tarjeta"})
        Me.cmbselecionestadodelacotizacion.Location = New System.Drawing.Point(148, 23)
        Me.cmbselecionestadodelacotizacion.Margin = New System.Windows.Forms.Padding(4)
        Me.cmbselecionestadodelacotizacion.Name = "cmbselecionestadodelacotizacion"
        Me.cmbselecionestadodelacotizacion.Size = New System.Drawing.Size(180, 26)
        Me.cmbselecionestadodelacotizacion.TabIndex = 56
        '
        'ButtonCalcular
        '
        Me.ButtonCalcular.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.ButtonCalcular.Location = New System.Drawing.Point(291, 193)
        Me.ButtonCalcular.Margin = New System.Windows.Forms.Padding(4)
        Me.ButtonCalcular.Name = "ButtonCalcular"
        Me.ButtonCalcular.Size = New System.Drawing.Size(148, 36)
        Me.ButtonCalcular.TabIndex = 79
        Me.ButtonCalcular.Text = "Calcular Precios"
        Me.ButtonCalcular.UseVisualStyleBackColor = False
        '
        'dgvlineas
        '
        Me.dgvlineas.AllowUserToAddRows = False
        Me.dgvlineas.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvlineas.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvlineas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvlineas.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvlineas.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvlineas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvlineas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvlineas.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.ProductosServicios, Me.Cantidad, Me.Precio})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvlineas.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvlineas.Location = New System.Drawing.Point(33, 36)
        Me.dgvlineas.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvlineas.Name = "dgvlineas"
        Me.dgvlineas.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvlineas.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvlineas.Size = New System.Drawing.Size(445, 130)
        Me.dgvlineas.TabIndex = 78
        '
        'ProductosServicios
        '
        Me.ProductosServicios.HeaderText = "Productos/Servicios"
        Me.ProductosServicios.Name = "ProductosServicios"
        Me.ProductosServicios.ReadOnly = True
        Me.ProductosServicios.Width = 186
        '
        'Cantidad
        '
        Me.Cantidad.HeaderText = "Cantidad"
        Me.Cantidad.Name = "Cantidad"
        Me.Cantidad.ReadOnly = True
        Me.Cantidad.Width = 99
        '
        'Precio
        '
        Me.Precio.HeaderText = "Precio"
        Me.Precio.Name = "Precio"
        Me.Precio.ReadOnly = True
        Me.Precio.Width = 82
        '
        'btnreset
        '
        Me.btnreset.BackColor = System.Drawing.Color.Red
        Me.btnreset.Location = New System.Drawing.Point(486, 40)
        Me.btnreset.Margin = New System.Windows.Forms.Padding(4)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(148, 36)
        Me.btnreset.TabIndex = 65
        Me.btnreset.Text = "Eliminar Linea"
        Me.btnreset.UseVisualStyleBackColor = False
        '
        'lbltotal
        '
        Me.lbltotal.AutoSize = True
        Me.lbltotal.Location = New System.Drawing.Point(380, 324)
        Me.lbltotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltotal.Name = "lbltotal"
        Me.lbltotal.Size = New System.Drawing.Size(46, 18)
        Me.lbltotal.TabIndex = 54
        Me.lbltotal.Text = "Total"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Location = New System.Drawing.Point(311, 324)
        Me.Label16.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(56, 18)
        Me.Label16.TabIndex = 53
        Me.Label16.Text = "Total="
        '
        'lblIVA
        '
        Me.lblIVA.AutoSize = True
        Me.lblIVA.Location = New System.Drawing.Point(380, 293)
        Me.lblIVA.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblIVA.Name = "lblIVA"
        Me.lblIVA.Size = New System.Drawing.Size(32, 18)
        Me.lblIVA.TabIndex = 52
        Me.lblIVA.Text = "IVA"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Location = New System.Drawing.Point(272, 293)
        Me.Label14.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(116, 18)
        Me.Label14.TabIndex = 51
        Me.Label14.Text = "Impuesto IVA="
        '
        'lbldescuento
        '
        Me.lbldescuento.AutoSize = True
        Me.lbldescuento.Location = New System.Drawing.Point(380, 262)
        Me.lbldescuento.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbldescuento.Name = "lbldescuento"
        Me.lbldescuento.Size = New System.Drawing.Size(89, 18)
        Me.lbldescuento.TabIndex = 50
        Me.lbldescuento.Text = "Descuento"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Location = New System.Drawing.Point(287, 261)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(99, 18)
        Me.Label12.TabIndex = 49
        Me.Label12.Text = "Descuento="
        '
        'lblsubtotal
        '
        Me.lblsubtotal.AutoSize = True
        Me.lblsubtotal.Location = New System.Drawing.Point(380, 234)
        Me.lblsubtotal.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblsubtotal.Name = "lblsubtotal"
        Me.lblsubtotal.Size = New System.Drawing.Size(70, 18)
        Me.lblsubtotal.TabIndex = 48
        Me.lblsubtotal.Text = "Subtotal"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(295, 234)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(80, 18)
        Me.Label11.TabIndex = 47
        Me.Label11.Text = "Subtotal="
        '
        'GroupBoxdatoscliente
        '
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblnumbertel)
        Me.GroupBoxdatoscliente.Controls.Add(Me.Label3)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lbltipocedula)
        Me.GroupBoxdatoscliente.Controls.Add(Me.Label2)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lbldireccion)
        Me.GroupBoxdatoscliente.Controls.Add(Me.Label6)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblnumbercel)
        Me.GroupBoxdatoscliente.Controls.Add(Me.Label5)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblemail)
        Me.GroupBoxdatoscliente.Controls.Add(Me.Label4)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblnumberid)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblshowid)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblnameclient)
        Me.GroupBoxdatoscliente.Controls.Add(Me.lblshownameclient)
        Me.GroupBoxdatoscliente.Location = New System.Drawing.Point(32, 86)
        Me.GroupBoxdatoscliente.Margin = New System.Windows.Forms.Padding(4)
        Me.GroupBoxdatoscliente.Name = "GroupBoxdatoscliente"
        Me.GroupBoxdatoscliente.Padding = New System.Windows.Forms.Padding(4)
        Me.GroupBoxdatoscliente.Size = New System.Drawing.Size(666, 154)
        Me.GroupBoxdatoscliente.TabIndex = 66
        Me.GroupBoxdatoscliente.TabStop = False
        Me.GroupBoxdatoscliente.Text = "Datos del cliente"
        Me.GroupBoxdatoscliente.Visible = False
        '
        'lblnumbertel
        '
        Me.lblnumbertel.AutoSize = True
        Me.lblnumbertel.Location = New System.Drawing.Point(90, 106)
        Me.lblnumbertel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnumbertel.Name = "lblnumbertel"
        Me.lblnumbertel.Size = New System.Drawing.Size(40, 18)
        Me.lblnumbertel.TabIndex = 71
        Me.lblnumbertel.Text = "#Tel"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(14, 106)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 18)
        Me.Label3.TabIndex = 70
        Me.Label3.Text = "Teléfono:"
        '
        'lbltipocedula
        '
        Me.lbltipocedula.AutoSize = True
        Me.lbltipocedula.Location = New System.Drawing.Point(358, 47)
        Me.lbltipocedula.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbltipocedula.Name = "lbltipocedula"
        Me.lbltipocedula.Size = New System.Drawing.Size(36, 18)
        Me.lbltipocedula.TabIndex = 69
        Me.lbltipocedula.Text = "tipo"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(234, 47)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(126, 18)
        Me.Label2.TabIndex = 68
        Me.Label2.Text = "Tipo de Cédula:"
        '
        'lbldireccion
        '
        Me.lbldireccion.AutoSize = True
        Me.lbldireccion.Location = New System.Drawing.Point(94, 126)
        Me.lbldireccion.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbldireccion.Name = "lbldireccion"
        Me.lbldireccion.Size = New System.Drawing.Size(77, 18)
        Me.lbldireccion.TabIndex = 67
        Me.lbldireccion.Text = "direccion"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(14, 126)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(85, 18)
        Me.Label6.TabIndex = 66
        Me.Label6.Text = "Dirección:"
        '
        'lblnumbercel
        '
        Me.lblnumbercel.AutoSize = True
        Me.lblnumbercel.Location = New System.Drawing.Point(93, 87)
        Me.lblnumbercel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnumbercel.Name = "lblnumbercel"
        Me.lblnumbercel.Size = New System.Drawing.Size(40, 18)
        Me.lblnumbercel.TabIndex = 65
        Me.lblnumbercel.Text = "#Tel"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(14, 87)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(79, 18)
        Me.Label5.TabIndex = 64
        Me.Label5.Text = "Teléfono:"
        '
        'lblemail
        '
        Me.lblemail.AutoSize = True
        Me.lblemail.Location = New System.Drawing.Point(170, 68)
        Me.lblemail.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblemail.Name = "lblemail"
        Me.lblemail.Size = New System.Drawing.Size(30, 18)
        Me.lblemail.TabIndex = 63
        Me.lblemail.Text = "#id"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(14, 68)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(157, 18)
        Me.Label4.TabIndex = 62
        Me.Label4.Text = "Correo Electrónico:"
        '
        'lblnumberid
        '
        Me.lblnumberid.AutoSize = True
        Me.lblnumberid.Location = New System.Drawing.Point(134, 47)
        Me.lblnumberid.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnumberid.Name = "lblnumberid"
        Me.lblnumberid.Size = New System.Drawing.Size(30, 18)
        Me.lblnumberid.TabIndex = 61
        Me.lblnumberid.Text = "#id"
        '
        'lblshowid
        '
        Me.lblshowid.AutoSize = True
        Me.lblshowid.Location = New System.Drawing.Point(14, 47)
        Me.lblshowid.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblshowid.Name = "lblshowid"
        Me.lblshowid.Size = New System.Drawing.Size(112, 18)
        Me.lblshowid.TabIndex = 60
        Me.lblshowid.Text = "Identificación:"
        '
        'lblnameclient
        '
        Me.lblnameclient.AutoSize = True
        Me.lblnameclient.Location = New System.Drawing.Point(90, 27)
        Me.lblnameclient.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnameclient.Name = "lblnameclient"
        Me.lblnameclient.Size = New System.Drawing.Size(49, 18)
        Me.lblnameclient.TabIndex = 59
        Me.lblnameclient.Text = "name"
        '
        'lblshownameclient
        '
        Me.lblshownameclient.AutoSize = True
        Me.lblshownameclient.Location = New System.Drawing.Point(14, 27)
        Me.lblshownameclient.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblshownameclient.Name = "lblshownameclient"
        Me.lblshownameclient.Size = New System.Drawing.Size(73, 18)
        Me.lblshownameclient.TabIndex = 58
        Me.lblshownameclient.Text = "Nombre:"
        '
        'btnrealizarcotizacion
        '
        Me.btnrealizarcotizacion.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnrealizarcotizacion.ForeColor = System.Drawing.Color.White
        Me.btnrealizarcotizacion.Location = New System.Drawing.Point(330, 244)
        Me.btnrealizarcotizacion.Margin = New System.Windows.Forms.Padding(4)
        Me.btnrealizarcotizacion.Name = "btnrealizarcotizacion"
        Me.btnrealizarcotizacion.Size = New System.Drawing.Size(184, 36)
        Me.btnrealizarcotizacion.TabIndex = 65
        Me.btnrealizarcotizacion.Text = "Buscar"
        Me.btnrealizarcotizacion.UseVisualStyleBackColor = False
        Me.btnrealizarcotizacion.Visible = False
        '
        'btnbuscarcliente
        '
        Me.btnbuscarcliente.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnbuscarcliente.Location = New System.Drawing.Point(331, 43)
        Me.btnbuscarcliente.Margin = New System.Windows.Forms.Padding(4)
        Me.btnbuscarcliente.Name = "btnbuscarcliente"
        Me.btnbuscarcliente.Size = New System.Drawing.Size(154, 36)
        Me.btnbuscarcliente.TabIndex = 64
        Me.btnbuscarcliente.Text = "Buscar Cliente"
        Me.btnbuscarcliente.UseVisualStyleBackColor = False
        '
        'lblnumerocotizador
        '
        Me.lblnumerocotizador.AutoSize = True
        Me.lblnumerocotizador.Location = New System.Drawing.Point(202, 12)
        Me.lblnumerocotizador.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnumerocotizador.Name = "lblnumerocotizador"
        Me.lblnumerocotizador.Size = New System.Drawing.Size(17, 18)
        Me.lblnumerocotizador.TabIndex = 63
        Me.lblnumerocotizador.Text = "#"
        '
        'lblnamenumcotizador
        '
        Me.lblnamenumcotizador.AutoSize = True
        Me.lblnamenumcotizador.Location = New System.Drawing.Point(15, 12)
        Me.lblnamenumcotizador.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblnamenumcotizador.Name = "lblnamenumcotizador"
        Me.lblnamenumcotizador.Size = New System.Drawing.Size(188, 18)
        Me.lblnamenumcotizador.TabIndex = 62
        Me.lblnamenumcotizador.Text = "Numero de Documento:"
        '
        'horayfecha
        '
        Me.horayfecha.Enabled = True
        '
        'frmcotizar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1005, 718)
        Me.Controls.Add(Me.GroupBoxTiempo)
        Me.Controls.Add(Me.GroupBoxLineascondesglose)
        Me.Controls.Add(Me.GroupBoxdatoscliente)
        Me.Controls.Add(Me.btnrealizarcotizacion)
        Me.Controls.Add(Me.btnbuscarcliente)
        Me.Controls.Add(Me.lblnumerocotizador)
        Me.Controls.Add(Me.lblnamenumcotizador)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmcotizar"
        Me.Text = "frmcotizar"
        Me.GroupBoxTiempo.ResumeLayout(False)
        Me.GroupBoxTiempo.PerformLayout()
        Me.GroupBoxLineascondesglose.ResumeLayout(False)
        Me.GroupBoxLineascondesglose.PerformLayout()
        Me.GroupBoxdatosdelacotizacion.ResumeLayout(False)
        Me.GroupBoxdatosdelacotizacion.PerformLayout()
        CType(Me.dgvlineas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxdatoscliente.ResumeLayout(False)
        Me.GroupBoxdatoscliente.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBoxTiempo As GroupBox
    Friend WithEvents lblhoranow As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lbldatenow As Label
    Friend WithEvents lblfecha As Label
    Friend WithEvents GroupBoxLineascondesglose As GroupBox
    Friend WithEvents btnfacturar As Button
    Friend WithEvents GroupBoxdatosdelacotizacion As GroupBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents txtboxiva As TextBox
    Friend WithEvents txtboxdescuento As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents cmbselecionestadodelacotizacion As ComboBox
    Friend WithEvents ButtonCalcular As Button
    Friend WithEvents dgvlineas As DataGridView
    Friend WithEvents ProductosServicios As DataGridViewTextBoxColumn
    Friend WithEvents Cantidad As DataGridViewTextBoxColumn
    Friend WithEvents Precio As DataGridViewTextBoxColumn
    Friend WithEvents btnreset As Button
    Friend WithEvents lbltotal As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents lblIVA As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents lbldescuento As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents lblsubtotal As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents GroupBoxdatoscliente As GroupBox
    Friend WithEvents lblnumbertel As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lbltipocedula As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents lbldireccion As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblnumbercel As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblemail As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents lblnumberid As Label
    Friend WithEvents lblshowid As Label
    Friend WithEvents lblnameclient As Label
    Friend WithEvents lblshownameclient As Label
    Friend WithEvents btnrealizarcotizacion As Button
    Friend WithEvents btnbuscarcliente As Button
    Friend WithEvents lblnumerocotizador As Label
    Friend WithEvents lblnamenumcotizador As Label
    Friend WithEvents horayfecha As Timer
End Class
