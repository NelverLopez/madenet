<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmfacturadorsettings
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
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.GroupBoxUtilidad = New System.Windows.Forms.GroupBox()
        Me.lblid = New System.Windows.Forms.Label()
        Me.ButtonEliminar = New System.Windows.Forms.Button()
        Me.ButtonAgregar = New System.Windows.Forms.Button()
        Me.TextBoxUtilidad = New System.Windows.Forms.TextBox()
        Me.lblutilidad = New System.Windows.Forms.Label()
        Me.dgvutilidad = New System.Windows.Forms.DataGridView()
        Me.panelsubmenu = New System.Windows.Forms.Panel()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnutilidad = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBoxUtilidad.SuspendLayout()
        CType(Me.dgvutilidad, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.panelsubmenu.SuspendLayout()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBoxUtilidad
        '
        Me.GroupBoxUtilidad.Controls.Add(Me.lblid)
        Me.GroupBoxUtilidad.Controls.Add(Me.ButtonEliminar)
        Me.GroupBoxUtilidad.Controls.Add(Me.ButtonAgregar)
        Me.GroupBoxUtilidad.Controls.Add(Me.TextBoxUtilidad)
        Me.GroupBoxUtilidad.Controls.Add(Me.lblutilidad)
        Me.GroupBoxUtilidad.Controls.Add(Me.dgvutilidad)
        Me.GroupBoxUtilidad.Location = New System.Drawing.Point(159, 93)
        Me.GroupBoxUtilidad.Name = "GroupBoxUtilidad"
        Me.GroupBoxUtilidad.Size = New System.Drawing.Size(391, 232)
        Me.GroupBoxUtilidad.TabIndex = 5
        Me.GroupBoxUtilidad.TabStop = False
        Me.GroupBoxUtilidad.Text = "Utilidad"
        Me.GroupBoxUtilidad.Visible = False
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(8, 97)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(21, 18)
        Me.lblid.TabIndex = 84
        Me.lblid.Text = "Id"
        '
        'ButtonEliminar
        '
        Me.ButtonEliminar.BackColor = System.Drawing.Color.Red
        Me.ButtonEliminar.ForeColor = System.Drawing.Color.Black
        Me.ButtonEliminar.Location = New System.Drawing.Point(306, 146)
        Me.ButtonEliminar.Name = "ButtonEliminar"
        Me.ButtonEliminar.Size = New System.Drawing.Size(79, 32)
        Me.ButtonEliminar.TabIndex = 83
        Me.ButtonEliminar.Text = "Eliminar"
        Me.ButtonEliminar.UseVisualStyleBackColor = False
        Me.ButtonEliminar.Visible = False
        '
        'ButtonAgregar
        '
        Me.ButtonAgregar.BackColor = System.Drawing.Color.Lime
        Me.ButtonAgregar.ForeColor = System.Drawing.Color.Black
        Me.ButtonAgregar.Location = New System.Drawing.Point(184, 58)
        Me.ButtonAgregar.Name = "ButtonAgregar"
        Me.ButtonAgregar.Size = New System.Drawing.Size(75, 32)
        Me.ButtonAgregar.TabIndex = 82
        Me.ButtonAgregar.Text = "Agregar"
        Me.ButtonAgregar.UseVisualStyleBackColor = False
        '
        'TextBoxUtilidad
        '
        Me.TextBoxUtilidad.Location = New System.Drawing.Point(93, 30)
        Me.TextBoxUtilidad.Name = "TextBoxUtilidad"
        Me.TextBoxUtilidad.Size = New System.Drawing.Size(100, 24)
        Me.TextBoxUtilidad.TabIndex = 81
        '
        'lblutilidad
        '
        Me.lblutilidad.AutoSize = True
        Me.lblutilidad.Location = New System.Drawing.Point(22, 19)
        Me.lblutilidad.Name = "lblutilidad"
        Me.lblutilidad.Size = New System.Drawing.Size(69, 18)
        Me.lblutilidad.TabIndex = 80
        Me.lblutilidad.Text = "Utilidad:"
        '
        'dgvutilidad
        '
        Me.dgvutilidad.AllowUserToAddRows = False
        Me.dgvutilidad.AllowUserToDeleteRows = False
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.White
        Me.dgvutilidad.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4
        Me.dgvutilidad.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvutilidad.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvutilidad.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvutilidad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvutilidad.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvutilidad.Location = New System.Drawing.Point(35, 97)
        Me.dgvutilidad.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvutilidad.Name = "dgvutilidad"
        Me.dgvutilidad.ReadOnly = True
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvutilidad.RowHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvutilidad.Size = New System.Drawing.Size(265, 97)
        Me.dgvutilidad.TabIndex = 79
        '
        'panelsubmenu
        '
        Me.panelsubmenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(133, Byte), Integer), CType(CType(66, Byte), Integer))
        Me.panelsubmenu.Controls.Add(Me.PictureBox3)
        Me.panelsubmenu.Controls.Add(Me.btnutilidad)
        Me.panelsubmenu.Dock = System.Windows.Forms.DockStyle.Right
        Me.panelsubmenu.Location = New System.Drawing.Point(682, 0)
        Me.panelsubmenu.Name = "panelsubmenu"
        Me.panelsubmenu.Size = New System.Drawing.Size(177, 449)
        Me.panelsubmenu.TabIndex = 4
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Madenet_v00.My.Resources.Resources._022_growth
        Me.PictureBox3.Location = New System.Drawing.Point(12, 22)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(40, 41)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 8
        Me.PictureBox3.TabStop = False
        '
        'btnutilidad
        '
        Me.btnutilidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnutilidad.ForeColor = System.Drawing.Color.Blue
        Me.btnutilidad.Location = New System.Drawing.Point(21, 22)
        Me.btnutilidad.Name = "btnutilidad"
        Me.btnutilidad.Size = New System.Drawing.Size(144, 41)
        Me.btnutilidad.TabIndex = 7
        Me.btnutilidad.Text = "Utilidad"
        Me.btnutilidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnutilidad.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(186, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(352, 29)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Configuración del Facturador"
        '
        'frmfacturadorsettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(859, 449)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBoxUtilidad)
        Me.Controls.Add(Me.panelsubmenu)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.Control
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmfacturadorsettings"
        Me.Text = "frmfacturadorsettings"
        Me.GroupBoxUtilidad.ResumeLayout(False)
        Me.GroupBoxUtilidad.PerformLayout()
        CType(Me.dgvutilidad, System.ComponentModel.ISupportInitialize).EndInit()
        Me.panelsubmenu.ResumeLayout(False)
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBoxUtilidad As GroupBox
    Friend WithEvents lblid As Label
    Friend WithEvents ButtonEliminar As Button
    Friend WithEvents ButtonAgregar As Button
    Friend WithEvents TextBoxUtilidad As TextBox
    Friend WithEvents lblutilidad As Label
    Friend WithEvents dgvutilidad As DataGridView
    Friend WithEvents panelsubmenu As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnutilidad As Button
    Friend WithEvents Label1 As Label
End Class
