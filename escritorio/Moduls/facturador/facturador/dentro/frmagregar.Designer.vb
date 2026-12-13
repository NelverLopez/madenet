<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmagregar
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmagregar))
        Me.lblUtilidad = New System.Windows.Forms.Label()
        Me.ComboBoxUtilidad = New System.Windows.Forms.ComboBox()
        Me.lblid = New System.Windows.Forms.Label()
        Me.CheckBoxVidrio = New System.Windows.Forms.RadioButton()
        Me.CheckBoxAccesorios = New System.Windows.Forms.RadioButton()
        Me.CheckBoxAluminio = New System.Windows.Forms.RadioButton()
        Me.dgvinventario = New System.Windows.Forms.DataGridView()
        Me.lblbuscardor = New System.Windows.Forms.Label()
        Me.txtbox_search = New System.Windows.Forms.TextBox()
        Me.btn_salir = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        CType(Me.dgvinventario, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblUtilidad
        '
        Me.lblUtilidad.AutoSize = True
        Me.lblUtilidad.Location = New System.Drawing.Point(101, 61)
        Me.lblUtilidad.Name = "lblUtilidad"
        Me.lblUtilidad.Size = New System.Drawing.Size(65, 16)
        Me.lblUtilidad.TabIndex = 100
        Me.lblUtilidad.Text = "Utilidad:"
        '
        'ComboBoxUtilidad
        '
        Me.ComboBoxUtilidad.FormattingEnabled = True
        Me.ComboBoxUtilidad.Location = New System.Drawing.Point(104, 82)
        Me.ComboBoxUtilidad.Name = "ComboBoxUtilidad"
        Me.ComboBoxUtilidad.Size = New System.Drawing.Size(121, 24)
        Me.ComboBoxUtilidad.TabIndex = 99
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(19, 114)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(40, 16)
        Me.lblid.TabIndex = 98
        Me.lblid.Text = "Dato"
        '
        'CheckBoxVidrio
        '
        Me.CheckBoxVidrio.AutoSize = True
        Me.CheckBoxVidrio.Location = New System.Drawing.Point(431, 16)
        Me.CheckBoxVidrio.Name = "CheckBoxVidrio"
        Me.CheckBoxVidrio.Size = New System.Drawing.Size(162, 20)
        Me.CheckBoxVidrio.TabIndex = 97
        Me.CheckBoxVidrio.TabStop = True
        Me.CheckBoxVidrio.Text = "Busqueda de Vidrio"
        Me.CheckBoxVidrio.UseVisualStyleBackColor = True
        '
        'CheckBoxAccesorios
        '
        Me.CheckBoxAccesorios.AutoSize = True
        Me.CheckBoxAccesorios.Location = New System.Drawing.Point(226, 16)
        Me.CheckBoxAccesorios.Name = "CheckBoxAccesorios"
        Me.CheckBoxAccesorios.Size = New System.Drawing.Size(199, 20)
        Me.CheckBoxAccesorios.TabIndex = 96
        Me.CheckBoxAccesorios.TabStop = True
        Me.CheckBoxAccesorios.Text = "Busqueda de Accesorios"
        Me.CheckBoxAccesorios.UseVisualStyleBackColor = True
        '
        'CheckBoxAluminio
        '
        Me.CheckBoxAluminio.AutoSize = True
        Me.CheckBoxAluminio.Location = New System.Drawing.Point(40, 16)
        Me.CheckBoxAluminio.Name = "CheckBoxAluminio"
        Me.CheckBoxAluminio.Size = New System.Drawing.Size(180, 20)
        Me.CheckBoxAluminio.TabIndex = 95
        Me.CheckBoxAluminio.TabStop = True
        Me.CheckBoxAluminio.Text = "Busqueda de Aluminio"
        Me.CheckBoxAluminio.UseVisualStyleBackColor = True
        '
        'dgvinventario
        '
        Me.dgvinventario.AllowUserToAddRows = False
        Me.dgvinventario.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvinventario.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvinventario.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvinventario.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvinventario.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvinventario.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvinventario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonFace
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvinventario.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvinventario.Location = New System.Drawing.Point(66, 114)
        Me.dgvinventario.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvinventario.Name = "dgvinventario"
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvinventario.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvinventario.Size = New System.Drawing.Size(835, 209)
        Me.dgvinventario.TabIndex = 91
        '
        'lblbuscardor
        '
        Me.lblbuscardor.AutoSize = True
        Me.lblbuscardor.Location = New System.Drawing.Point(266, 61)
        Me.lblbuscardor.Name = "lblbuscardor"
        Me.lblbuscardor.Size = New System.Drawing.Size(59, 16)
        Me.lblbuscardor.TabIndex = 93
        Me.lblbuscardor.Text = "Buscar:"
        '
        'txtbox_search
        '
        Me.txtbox_search.Location = New System.Drawing.Point(269, 84)
        Me.txtbox_search.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.txtbox_search.Name = "txtbox_search"
        Me.txtbox_search.Size = New System.Drawing.Size(353, 22)
        Me.txtbox_search.TabIndex = 92
        '
        'btn_salir
        '
        Me.btn_salir.BackColor = System.Drawing.Color.Red
        Me.btn_salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_salir.ForeColor = System.Drawing.Color.White
        Me.btn_salir.Location = New System.Drawing.Point(915, 12)
        Me.btn_salir.Name = "btn_salir"
        Me.btn_salir.Size = New System.Drawing.Size(49, 26)
        Me.btn_salir.TabIndex = 90
        Me.btn_salir.Text = "X"
        Me.btn_salir.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(628, 76)
        Me.PictureBox1.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(37, 30)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 94
        Me.PictureBox1.TabStop = False
        '
        'frmagregar
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(976, 354)
        Me.Controls.Add(Me.lblUtilidad)
        Me.Controls.Add(Me.ComboBoxUtilidad)
        Me.Controls.Add(Me.lblid)
        Me.Controls.Add(Me.CheckBoxVidrio)
        Me.Controls.Add(Me.CheckBoxAccesorios)
        Me.Controls.Add(Me.CheckBoxAluminio)
        Me.Controls.Add(Me.dgvinventario)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblbuscardor)
        Me.Controls.Add(Me.txtbox_search)
        Me.Controls.Add(Me.btn_salir)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmagregar"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmagregar"
        CType(Me.dgvinventario, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblUtilidad As Label
    Friend WithEvents ComboBoxUtilidad As ComboBox
    Friend WithEvents lblid As Label
    Friend WithEvents CheckBoxVidrio As RadioButton
    Friend WithEvents CheckBoxAccesorios As RadioButton
    Friend WithEvents CheckBoxAluminio As RadioButton
    Friend WithEvents dgvinventario As DataGridView
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblbuscardor As Label
    Friend WithEvents txtbox_search As TextBox
    Friend WithEvents btn_salir As Button
End Class
