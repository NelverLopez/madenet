<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmclientes2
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmclientes2))
        Me.RadioButtonediarseleccion = New System.Windows.Forms.RadioButton()
        Me.RadioButtonbuscarclientes = New System.Windows.Forms.RadioButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnelminar = New System.Windows.Forms.Button()
        Me.btnagregar = New System.Windows.Forms.Button()
        Me.lblbuscardor = New System.Windows.Forms.Label()
        Me.dgvclientes = New System.Windows.Forms.DataGridView()
        Me.btnactualizar = New System.Windows.Forms.Button()
        Me.txtbox_search = New System.Windows.Forms.TextBox()
        Me.btn_salir = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.lblid2 = New System.Windows.Forms.Label()
        Me.lblid = New System.Windows.Forms.Label()
        CType(Me.dgvclientes, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RadioButtonediarseleccion
        '
        Me.RadioButtonediarseleccion.AutoSize = True
        Me.RadioButtonediarseleccion.Location = New System.Drawing.Point(172, 88)
        Me.RadioButtonediarseleccion.Name = "RadioButtonediarseleccion"
        Me.RadioButtonediarseleccion.Size = New System.Drawing.Size(126, 20)
        Me.RadioButtonediarseleccion.TabIndex = 57
        Me.RadioButtonediarseleccion.TabStop = True
        Me.RadioButtonediarseleccion.Text = "Editar Clientes"
        Me.RadioButtonediarseleccion.UseVisualStyleBackColor = True
        '
        'RadioButtonbuscarclientes
        '
        Me.RadioButtonbuscarclientes.AutoSize = True
        Me.RadioButtonbuscarclientes.Location = New System.Drawing.Point(33, 87)
        Me.RadioButtonbuscarclientes.Name = "RadioButtonbuscarclientes"
        Me.RadioButtonbuscarclientes.Size = New System.Drawing.Size(133, 20)
        Me.RadioButtonbuscarclientes.TabIndex = 56
        Me.RadioButtonbuscarclientes.TabStop = True
        Me.RadioButtonbuscarclientes.Text = "Buscar Clientes"
        Me.RadioButtonbuscarclientes.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(318, 20)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(162, 20)
        Me.Label2.TabIndex = 55
        Me.Label2.Text = "Busqueda de clientes"
        '
        'btnelminar
        '
        Me.btnelminar.Location = New System.Drawing.Point(23, 218)
        Me.btnelminar.Name = "btnelminar"
        Me.btnelminar.Size = New System.Drawing.Size(86, 29)
        Me.btnelminar.TabIndex = 54
        Me.btnelminar.Text = "Eliminar"
        Me.btnelminar.UseVisualStyleBackColor = True
        '
        'btnagregar
        '
        Me.btnagregar.Location = New System.Drawing.Point(44, 20)
        Me.btnagregar.Name = "btnagregar"
        Me.btnagregar.Size = New System.Drawing.Size(122, 44)
        Me.btnagregar.TabIndex = 53
        Me.btnagregar.Text = "Registrar Nuevo Cliente"
        Me.btnagregar.UseVisualStyleBackColor = True
        '
        'lblbuscardor
        '
        Me.lblbuscardor.AutoSize = True
        Me.lblbuscardor.Location = New System.Drawing.Point(301, 68)
        Me.lblbuscardor.Name = "lblbuscardor"
        Me.lblbuscardor.Size = New System.Drawing.Size(59, 16)
        Me.lblbuscardor.TabIndex = 51
        Me.lblbuscardor.Text = "Buscar:"
        '
        'dgvclientes
        '
        Me.dgvclientes.AllowUserToAddRows = False
        Me.dgvclientes.AllowUserToDeleteRows = False
        Me.dgvclientes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvclientes.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvclientes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvclientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvclientes.Location = New System.Drawing.Point(115, 115)
        Me.dgvclientes.Name = "dgvclientes"
        Me.dgvclientes.Size = New System.Drawing.Size(642, 228)
        Me.dgvclientes.TabIndex = 50
        '
        'btnactualizar
        '
        Me.btnactualizar.Location = New System.Drawing.Point(23, 152)
        Me.btnactualizar.Name = "btnactualizar"
        Me.btnactualizar.Size = New System.Drawing.Size(86, 29)
        Me.btnactualizar.TabIndex = 49
        Me.btnactualizar.Text = "Actualizar"
        Me.btnactualizar.UseVisualStyleBackColor = True
        '
        'txtbox_search
        '
        Me.txtbox_search.Location = New System.Drawing.Point(304, 87)
        Me.txtbox_search.Name = "txtbox_search"
        Me.txtbox_search.Size = New System.Drawing.Size(299, 22)
        Me.txtbox_search.TabIndex = 48
        '
        'btn_salir
        '
        Me.btn_salir.BackColor = System.Drawing.Color.Red
        Me.btn_salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_salir.ForeColor = System.Drawing.Color.White
        Me.btn_salir.Location = New System.Drawing.Point(766, 8)
        Me.btn_salir.Name = "btn_salir"
        Me.btn_salir.Size = New System.Drawing.Size(49, 26)
        Me.btn_salir.TabIndex = 47
        Me.btn_salir.Text = "X"
        Me.btn_salir.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(609, 87)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(28, 20)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 52
        Me.PictureBox1.TabStop = False
        '
        'lblid2
        '
        Me.lblid2.AutoSize = True
        Me.lblid2.Location = New System.Drawing.Point(89, 327)
        Me.lblid2.Name = "lblid2"
        Me.lblid2.Size = New System.Drawing.Size(20, 16)
        Me.lblid2.TabIndex = 59
        Me.lblid2.Text = "id"
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(763, 327)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(20, 16)
        Me.lblid.TabIndex = 58
        Me.lblid.Text = "id"
        '
        'frmclientes2
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(827, 361)
        Me.Controls.Add(Me.lblid2)
        Me.Controls.Add(Me.lblid)
        Me.Controls.Add(Me.RadioButtonediarseleccion)
        Me.Controls.Add(Me.RadioButtonbuscarclientes)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.btnelminar)
        Me.Controls.Add(Me.btnagregar)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblbuscardor)
        Me.Controls.Add(Me.dgvclientes)
        Me.Controls.Add(Me.btnactualizar)
        Me.Controls.Add(Me.txtbox_search)
        Me.Controls.Add(Me.btn_salir)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmclientes2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmclientes2"
        CType(Me.dgvclientes, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RadioButtonediarseleccion As RadioButton
    Friend WithEvents RadioButtonbuscarclientes As RadioButton
    Friend WithEvents Label2 As Label
    Friend WithEvents btnelminar As Button
    Friend WithEvents btnagregar As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents lblbuscardor As Label
    Friend WithEvents dgvclientes As DataGridView
    Friend WithEvents btnactualizar As Button
    Friend WithEvents txtbox_search As TextBox
    Friend WithEvents btn_salir As Button
    Friend WithEvents lblid2 As Label
    Friend WithEvents lblid As Label
End Class
