<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmsettingscotizador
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBoxPaquetes = New System.Windows.Forms.GroupBox()
        Me.ButtonEliminar = New System.Windows.Forms.Button()
        Me.lblid = New System.Windows.Forms.Label()
        Me.TextBoxnombrepaquete = New System.Windows.Forms.TextBox()
        Me.dgvpaquetes = New System.Windows.Forms.DataGridView()
        Me.Buttonregistrarnombre = New System.Windows.Forms.Button()
        Me.lblnombrepaquete = New System.Windows.Forms.Label()
        Me.panelsubmenu = New System.Windows.Forms.Panel()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnpaquete = New System.Windows.Forms.Button()
        Me.GroupBoxPaquetes.SuspendLayout()
        CType(Me.dgvpaquetes, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelsubmenu.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(277, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(338, 29)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Configuración del Cotizador"
        '
        'GroupBoxPaquetes
        '
        Me.GroupBoxPaquetes.Controls.Add(Me.ButtonEliminar)
        Me.GroupBoxPaquetes.Controls.Add(Me.lblid)
        Me.GroupBoxPaquetes.Controls.Add(Me.TextBoxnombrepaquete)
        Me.GroupBoxPaquetes.Controls.Add(Me.dgvpaquetes)
        Me.GroupBoxPaquetes.Controls.Add(Me.Buttonregistrarnombre)
        Me.GroupBoxPaquetes.Controls.Add(Me.lblnombrepaquete)
        Me.GroupBoxPaquetes.Location = New System.Drawing.Point(30, 91)
        Me.GroupBoxPaquetes.Name = "GroupBoxPaquetes"
        Me.GroupBoxPaquetes.Size = New System.Drawing.Size(812, 255)
        Me.GroupBoxPaquetes.TabIndex = 7
        Me.GroupBoxPaquetes.TabStop = False
        Me.GroupBoxPaquetes.Text = "Configuración de Paquetes"
        Me.GroupBoxPaquetes.Visible = False
        '
        'ButtonEliminar
        '
        Me.ButtonEliminar.BackColor = System.Drawing.Color.Red
        Me.ButtonEliminar.Location = New System.Drawing.Point(300, 136)
        Me.ButtonEliminar.Name = "ButtonEliminar"
        Me.ButtonEliminar.Size = New System.Drawing.Size(88, 36)
        Me.ButtonEliminar.TabIndex = 77
        Me.ButtonEliminar.Text = "Eliminar"
        Me.ButtonEliminar.UseVisualStyleBackColor = False
        Me.ButtonEliminar.Visible = False
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(392, 12)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(24, 18)
        Me.lblid.TabIndex = 76
        Me.lblid.Text = "ID"
        '
        'TextBoxnombrepaquete
        '
        Me.TextBoxnombrepaquete.Location = New System.Drawing.Point(222, 55)
        Me.TextBoxnombrepaquete.Name = "TextBoxnombrepaquete"
        Me.TextBoxnombrepaquete.Size = New System.Drawing.Size(144, 24)
        Me.TextBoxnombrepaquete.TabIndex = 75
        '
        'dgvpaquetes
        '
        Me.dgvpaquetes.AllowUserToAddRows = False
        Me.dgvpaquetes.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvpaquetes.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvpaquetes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvpaquetes.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvpaquetes.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvpaquetes.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvpaquetes.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvpaquetes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvpaquetes.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvpaquetes.Location = New System.Drawing.Point(395, 34)
        Me.dgvpaquetes.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvpaquetes.Name = "dgvpaquetes"
        Me.dgvpaquetes.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvpaquetes.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvpaquetes.Size = New System.Drawing.Size(364, 138)
        Me.dgvpaquetes.TabIndex = 74
        '
        'Buttonregistrarnombre
        '
        Me.Buttonregistrarnombre.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Buttonregistrarnombre.Location = New System.Drawing.Point(248, 85)
        Me.Buttonregistrarnombre.Name = "Buttonregistrarnombre"
        Me.Buttonregistrarnombre.Size = New System.Drawing.Size(88, 36)
        Me.Buttonregistrarnombre.TabIndex = 1
        Me.Buttonregistrarnombre.Text = "Agregar"
        Me.Buttonregistrarnombre.UseVisualStyleBackColor = False
        '
        'lblnombrepaquete
        '
        Me.lblnombrepaquete.AutoSize = True
        Me.lblnombrepaquete.Location = New System.Drawing.Point(24, 34)
        Me.lblnombrepaquete.Name = "lblnombrepaquete"
        Me.lblnombrepaquete.Size = New System.Drawing.Size(199, 18)
        Me.lblnombrepaquete.TabIndex = 0
        Me.lblnombrepaquete.Text = "Nombre de los Paquetes:"
        '
        'panelsubmenu
        '
        Me.panelsubmenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(133, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.panelsubmenu.Controls.Add(Me.PictureBox3)
        Me.panelsubmenu.Controls.Add(Me.btnpaquete)
        Me.panelsubmenu.Dock = System.Windows.Forms.DockStyle.Right
        Me.panelsubmenu.Location = New System.Drawing.Point(877, 0)
        Me.panelsubmenu.Name = "panelsubmenu"
        Me.panelsubmenu.Size = New System.Drawing.Size(177, 461)
        Me.panelsubmenu.TabIndex = 6
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Madenet_v00.My.Resources.Resources._1554561
        Me.PictureBox3.Location = New System.Drawing.Point(12, 23)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(42, 39)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 8
        Me.PictureBox3.TabStop = False
        '
        'btnpaquete
        '
        Me.btnpaquete.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnpaquete.ForeColor = System.Drawing.Color.Blue
        Me.btnpaquete.Location = New System.Drawing.Point(21, 22)
        Me.btnpaquete.Name = "btnpaquete"
        Me.btnpaquete.Size = New System.Drawing.Size(144, 41)
        Me.btnpaquete.TabIndex = 7
        Me.btnpaquete.Text = "Paquetes"
        Me.btnpaquete.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnpaquete.UseVisualStyleBackColor = True
        '
        'frmsettingscotizador
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1054, 461)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBoxPaquetes)
        Me.Controls.Add(Me.panelsubmenu)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmsettingscotizador"
        Me.Text = "frmsettingscotizador"
        Me.GroupBoxPaquetes.ResumeLayout(False)
        Me.GroupBoxPaquetes.PerformLayout()
        CType(Me.dgvpaquetes, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelsubmenu.ResumeLayout(False)
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBoxPaquetes As GroupBox
    Friend WithEvents ButtonEliminar As Button
    Friend WithEvents lblid As Label
    Friend WithEvents TextBoxnombrepaquete As TextBox
    Friend WithEvents dgvpaquetes As DataGridView
    Friend WithEvents Buttonregistrarnombre As Button
    Friend WithEvents lblnombrepaquete As Label
    Friend WithEvents panelsubmenu As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnpaquete As Button
End Class
