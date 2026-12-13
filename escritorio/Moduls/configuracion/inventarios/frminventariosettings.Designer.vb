<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frminventariosettings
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.GroupBoxCategoria = New System.Windows.Forms.GroupBox()
        Me.btnactualizarcategoria = New System.Windows.Forms.Button()
        Me.lblid2 = New System.Windows.Forms.Label()
        Me.btnmodificar = New System.Windows.Forms.Button()
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.dgvcategorias = New System.Windows.Forms.DataGridView()
        Me.btnagregar = New System.Windows.Forms.Button()
        Me.txtboxcategoria = New System.Windows.Forms.TextBox()
        Me.lblcategoria = New System.Windows.Forms.Label()
        Me.GroupBoxcolorvidrio = New System.Windows.Forms.GroupBox()
        Me.lblid = New System.Windows.Forms.Label()
        Me.btnactualizar = New System.Windows.Forms.Button()
        Me.btneleminar = New System.Windows.Forms.Button()
        Me.dgvconfcolores = New System.Windows.Forms.DataGridView()
        Me.lblcolor = New System.Windows.Forms.Label()
        Me.TextBoxcolor = New System.Windows.Forms.TextBox()
        Me.btncoloragregar = New System.Windows.Forms.Button()
        Me.panelsubmenu = New System.Windows.Forms.Panel()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btninventario = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBoxCategoria.SuspendLayout()
        CType(Me.dgvcategorias, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBoxcolorvidrio.SuspendLayout()
        CType(Me.dgvconfcolores, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelsubmenu.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBoxCategoria
        '
        Me.GroupBoxCategoria.Controls.Add(Me.btnactualizarcategoria)
        Me.GroupBoxCategoria.Controls.Add(Me.lblid2)
        Me.GroupBoxCategoria.Controls.Add(Me.btnmodificar)
        Me.GroupBoxCategoria.Controls.Add(Me.btneliminar)
        Me.GroupBoxCategoria.Controls.Add(Me.dgvcategorias)
        Me.GroupBoxCategoria.Controls.Add(Me.btnagregar)
        Me.GroupBoxCategoria.Controls.Add(Me.txtboxcategoria)
        Me.GroupBoxCategoria.Controls.Add(Me.lblcategoria)
        Me.GroupBoxCategoria.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBoxCategoria.ForeColor = System.Drawing.Color.Black
        Me.GroupBoxCategoria.Location = New System.Drawing.Point(25, 120)
        Me.GroupBoxCategoria.Name = "GroupBoxCategoria"
        Me.GroupBoxCategoria.Size = New System.Drawing.Size(749, 225)
        Me.GroupBoxCategoria.TabIndex = 7
        Me.GroupBoxCategoria.TabStop = False
        Me.GroupBoxCategoria.Text = "Categoría"
        Me.GroupBoxCategoria.Visible = False
        '
        'btnactualizarcategoria
        '
        Me.btnactualizarcategoria.BackColor = System.Drawing.Color.Yellow
        Me.btnactualizarcategoria.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btnactualizarcategoria.Location = New System.Drawing.Point(269, 87)
        Me.btnactualizarcategoria.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnactualizarcategoria.Name = "btnactualizarcategoria"
        Me.btnactualizarcategoria.Size = New System.Drawing.Size(94, 30)
        Me.btnactualizarcategoria.TabIndex = 73
        Me.btnactualizarcategoria.Text = "Actualizar"
        Me.btnactualizarcategoria.UseVisualStyleBackColor = False
        '
        'lblid2
        '
        Me.lblid2.AutoSize = True
        Me.lblid2.ForeColor = System.Drawing.Color.Transparent
        Me.lblid2.Location = New System.Drawing.Point(721, 20)
        Me.lblid2.Name = "lblid2"
        Me.lblid2.Size = New System.Drawing.Size(21, 18)
        Me.lblid2.TabIndex = 72
        Me.lblid2.Text = "lb"
        '
        'btnmodificar
        '
        Me.btnmodificar.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnmodificar.ForeColor = System.Drawing.Color.Black
        Me.btnmodificar.Location = New System.Drawing.Point(166, 108)
        Me.btnmodificar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btnmodificar.Name = "btnmodificar"
        Me.btnmodificar.Size = New System.Drawing.Size(97, 33)
        Me.btnmodificar.TabIndex = 71
        Me.btnmodificar.Text = "Modificar"
        Me.btnmodificar.UseVisualStyleBackColor = False
        Me.btnmodificar.Visible = False
        '
        'btneliminar
        '
        Me.btneliminar.BackColor = System.Drawing.Color.Red
        Me.btneliminar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btneliminar.Location = New System.Drawing.Point(295, 24)
        Me.btneliminar.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(82, 30)
        Me.btneliminar.TabIndex = 69
        Me.btneliminar.Text = "Eliminar"
        Me.btneliminar.UseVisualStyleBackColor = False
        Me.btneliminar.Visible = False
        '
        'dgvcategorias
        '
        Me.dgvcategorias.AllowUserToAddRows = False
        Me.dgvcategorias.AllowUserToDeleteRows = False
        Me.dgvcategorias.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvcategorias.Location = New System.Drawing.Point(383, 23)
        Me.dgvcategorias.Name = "dgvcategorias"
        Me.dgvcategorias.ReadOnly = True
        Me.dgvcategorias.Size = New System.Drawing.Size(332, 150)
        Me.dgvcategorias.TabIndex = 3
        '
        'btnagregar
        '
        Me.btnagregar.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnagregar.Location = New System.Drawing.Point(157, 96)
        Me.btnagregar.Name = "btnagregar"
        Me.btnagregar.Size = New System.Drawing.Size(78, 33)
        Me.btnagregar.TabIndex = 2
        Me.btnagregar.Text = "Agregar"
        Me.btnagregar.UseVisualStyleBackColor = False
        '
        'txtboxcategoria
        '
        Me.txtboxcategoria.Location = New System.Drawing.Point(121, 56)
        Me.txtboxcategoria.Name = "txtboxcategoria"
        Me.txtboxcategoria.Size = New System.Drawing.Size(157, 24)
        Me.txtboxcategoria.TabIndex = 1
        '
        'lblcategoria
        '
        Me.lblcategoria.AutoSize = True
        Me.lblcategoria.ForeColor = System.Drawing.Color.Transparent
        Me.lblcategoria.Location = New System.Drawing.Point(6, 35)
        Me.lblcategoria.Name = "lblcategoria"
        Me.lblcategoria.Size = New System.Drawing.Size(149, 18)
        Me.lblcategoria.TabIndex = 0
        Me.lblcategoria.Text = "Agregar Categoría:"
        '
        'GroupBoxcolorvidrio
        '
        Me.GroupBoxcolorvidrio.Controls.Add(Me.lblid)
        Me.GroupBoxcolorvidrio.Controls.Add(Me.btnactualizar)
        Me.GroupBoxcolorvidrio.Controls.Add(Me.btneleminar)
        Me.GroupBoxcolorvidrio.Controls.Add(Me.dgvconfcolores)
        Me.GroupBoxcolorvidrio.Controls.Add(Me.lblcolor)
        Me.GroupBoxcolorvidrio.Controls.Add(Me.TextBoxcolor)
        Me.GroupBoxcolorvidrio.Controls.Add(Me.btncoloragregar)
        Me.GroupBoxcolorvidrio.Location = New System.Drawing.Point(145, 99)
        Me.GroupBoxcolorvidrio.Name = "GroupBoxcolorvidrio"
        Me.GroupBoxcolorvidrio.Size = New System.Drawing.Size(468, 310)
        Me.GroupBoxcolorvidrio.TabIndex = 6
        Me.GroupBoxcolorvidrio.TabStop = False
        Me.GroupBoxcolorvidrio.Text = "Color de Vidrio"
        Me.GroupBoxcolorvidrio.Visible = False
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.ForeColor = System.Drawing.Color.Transparent
        Me.lblid.Location = New System.Drawing.Point(61, 261)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(21, 18)
        Me.lblid.TabIndex = 76
        Me.lblid.Text = "lb"
        '
        'btnactualizar
        '
        Me.btnactualizar.BackColor = System.Drawing.Color.DodgerBlue
        Me.btnactualizar.Location = New System.Drawing.Point(222, 94)
        Me.btnactualizar.Name = "btnactualizar"
        Me.btnactualizar.Size = New System.Drawing.Size(90, 29)
        Me.btnactualizar.TabIndex = 75
        Me.btnactualizar.Text = "Actualizar"
        Me.btnactualizar.UseVisualStyleBackColor = False
        '
        'btneleminar
        '
        Me.btneleminar.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btneleminar.Location = New System.Drawing.Point(6, 175)
        Me.btneleminar.Name = "btneleminar"
        Me.btneleminar.Size = New System.Drawing.Size(75, 30)
        Me.btneleminar.TabIndex = 74
        Me.btneleminar.Text = "Eliminar"
        Me.btneleminar.UseVisualStyleBackColor = False
        Me.btneleminar.Visible = False
        '
        'dgvconfcolores
        '
        Me.dgvconfcolores.AllowUserToAddRows = False
        Me.dgvconfcolores.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvconfcolores.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvconfcolores.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvconfcolores.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvconfcolores.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvconfcolores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvconfcolores.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvconfcolores.Location = New System.Drawing.Point(88, 130)
        Me.dgvconfcolores.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvconfcolores.Name = "dgvconfcolores"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvconfcolores.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvconfcolores.Size = New System.Drawing.Size(362, 147)
        Me.dgvconfcolores.TabIndex = 73
        '
        'lblcolor
        '
        Me.lblcolor.AutoSize = True
        Me.lblcolor.ForeColor = System.Drawing.Color.White
        Me.lblcolor.Location = New System.Drawing.Point(13, 43)
        Me.lblcolor.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblcolor.Name = "lblcolor"
        Me.lblcolor.Size = New System.Drawing.Size(55, 18)
        Me.lblcolor.TabIndex = 4
        Me.lblcolor.Text = "Color:"
        '
        'TextBoxcolor
        '
        Me.TextBoxcolor.Location = New System.Drawing.Point(68, 43)
        Me.TextBoxcolor.Name = "TextBoxcolor"
        Me.TextBoxcolor.Size = New System.Drawing.Size(100, 24)
        Me.TextBoxcolor.TabIndex = 1
        '
        'btncoloragregar
        '
        Me.btncoloragregar.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btncoloragregar.Location = New System.Drawing.Point(80, 71)
        Me.btncoloragregar.Name = "btncoloragregar"
        Me.btncoloragregar.Size = New System.Drawing.Size(75, 26)
        Me.btncoloragregar.TabIndex = 0
        Me.btncoloragregar.Text = "Agregar "
        Me.btncoloragregar.UseVisualStyleBackColor = False
        '
        'panelsubmenu
        '
        Me.panelsubmenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(133, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.panelsubmenu.Controls.Add(Me.PictureBox1)
        Me.panelsubmenu.Controls.Add(Me.Button1)
        Me.panelsubmenu.Controls.Add(Me.PictureBox3)
        Me.panelsubmenu.Controls.Add(Me.btninventario)
        Me.panelsubmenu.Dock = System.Windows.Forms.DockStyle.Right
        Me.panelsubmenu.Location = New System.Drawing.Point(806, 0)
        Me.panelsubmenu.Name = "panelsubmenu"
        Me.panelsubmenu.Size = New System.Drawing.Size(177, 523)
        Me.panelsubmenu.TabIndex = 5
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Madenet_v00.My.Resources.Resources.Letras
        Me.PictureBox1.Location = New System.Drawing.Point(12, 109)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(56, 41)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 10
        Me.PictureBox1.TabStop = False
        '
        'Button1
        '
        Me.Button1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ForeColor = System.Drawing.Color.Blue
        Me.Button1.Location = New System.Drawing.Point(21, 109)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(144, 41)
        Me.Button1.TabIndex = 9
        Me.Button1.Text = "Categorias"
        Me.Button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.Button1.UseVisualStyleBackColor = True
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Madenet_v00.My.Resources.Resources.paletacolores
        Me.PictureBox3.Location = New System.Drawing.Point(12, 22)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(42, 41)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 8
        Me.PictureBox3.TabStop = False
        '
        'btninventario
        '
        Me.btninventario.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btninventario.ForeColor = System.Drawing.Color.Blue
        Me.btninventario.Location = New System.Drawing.Point(21, 22)
        Me.btninventario.Name = "btninventario"
        Me.btninventario.Size = New System.Drawing.Size(144, 41)
        Me.btninventario.TabIndex = 7
        Me.btninventario.Text = "Tipos de Color"
        Me.btninventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btninventario.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(240, 17)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(308, 25)
        Me.Label1.TabIndex = 4
        Me.Label1.Text = "Configuración del Inventario"
        '
        'frminventariosettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(983, 523)
        Me.Controls.Add(Me.GroupBoxCategoria)
        Me.Controls.Add(Me.GroupBoxcolorvidrio)
        Me.Controls.Add(Me.panelsubmenu)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frminventariosettings"
        Me.Text = "frminventariosettings"
        Me.GroupBoxCategoria.ResumeLayout(False)
        Me.GroupBoxCategoria.PerformLayout()
        CType(Me.dgvcategorias, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBoxcolorvidrio.ResumeLayout(False)
        Me.GroupBoxcolorvidrio.PerformLayout()
        CType(Me.dgvconfcolores, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelsubmenu.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBoxCategoria As GroupBox
    Friend WithEvents btnactualizarcategoria As Button
    Friend WithEvents lblid2 As Label
    Friend WithEvents btnmodificar As Button
    Friend WithEvents btneliminar As Button
    Friend WithEvents dgvcategorias As DataGridView
    Friend WithEvents btnagregar As Button
    Friend WithEvents txtboxcategoria As TextBox
    Friend WithEvents lblcategoria As Label
    Friend WithEvents GroupBoxcolorvidrio As GroupBox
    Friend WithEvents lblid As Label
    Friend WithEvents btnactualizar As Button
    Friend WithEvents btneleminar As Button
    Friend WithEvents dgvconfcolores As DataGridView
    Friend WithEvents lblcolor As Label
    Friend WithEvents TextBoxcolor As TextBox
    Friend WithEvents btncoloragregar As Button
    Friend WithEvents panelsubmenu As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btninventario As Button
    Friend WithEvents Label1 As Label
End Class
