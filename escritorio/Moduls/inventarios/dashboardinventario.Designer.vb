<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dashboardinventario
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
        Me.panelcontenedor = New System.Windows.Forms.Panel()
        Me.panelsubmenu = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.btnreporteaccesorios = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.btnreportevidrio = New System.Windows.Forms.Button()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.btnreportealuminio = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnaccesorios = New System.Windows.Forms.Button()
        Me.btnvidrio = New System.Windows.Forms.Button()
        Me.btnaluminio = New System.Windows.Forms.Button()
        Me.panelsubmenu.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelcontenedor
        '
        Me.panelcontenedor.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.panelcontenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelcontenedor.Location = New System.Drawing.Point(0, 88)
        Me.panelcontenedor.Name = "panelcontenedor"
        Me.panelcontenedor.Size = New System.Drawing.Size(907, 459)
        Me.panelcontenedor.TabIndex = 8
        '
        'panelsubmenu
        '
        Me.panelsubmenu.BackColor = System.Drawing.Color.Maroon
        Me.panelsubmenu.Controls.Add(Me.PictureBox2)
        Me.panelsubmenu.Controls.Add(Me.btnreporteaccesorios)
        Me.panelsubmenu.Controls.Add(Me.PictureBox1)
        Me.panelsubmenu.Controls.Add(Me.btnreportevidrio)
        Me.panelsubmenu.Controls.Add(Me.PictureBox3)
        Me.panelsubmenu.Controls.Add(Me.btnreportealuminio)
        Me.panelsubmenu.Dock = System.Windows.Forms.DockStyle.Right
        Me.panelsubmenu.Location = New System.Drawing.Point(907, 88)
        Me.panelsubmenu.Name = "panelsubmenu"
        Me.panelsubmenu.Size = New System.Drawing.Size(154, 459)
        Me.panelsubmenu.TabIndex = 6
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = Global.Madenet_v00.My.Resources.Resources._81518
        Me.PictureBox2.Location = New System.Drawing.Point(102, 270)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(56, 54)
        Me.PictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox2.TabIndex = 12
        Me.PictureBox2.TabStop = False
        '
        'btnreporteaccesorios
        '
        Me.btnreporteaccesorios.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreporteaccesorios.ForeColor = System.Drawing.Color.Blue
        Me.btnreporteaccesorios.Location = New System.Drawing.Point(14, 270)
        Me.btnreporteaccesorios.Name = "btnreporteaccesorios"
        Me.btnreporteaccesorios.Size = New System.Drawing.Size(144, 54)
        Me.btnreporteaccesorios.TabIndex = 11
        Me.btnreporteaccesorios.Text = "Reporte de Accesorios"
        Me.btnreporteaccesorios.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreporteaccesorios.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Madenet_v00.My.Resources.Resources._81518
        Me.PictureBox1.Location = New System.Drawing.Point(109, 169)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(49, 53)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 10
        Me.PictureBox1.TabStop = False
        '
        'btnreportevidrio
        '
        Me.btnreportevidrio.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreportevidrio.ForeColor = System.Drawing.Color.Blue
        Me.btnreportevidrio.Location = New System.Drawing.Point(14, 169)
        Me.btnreportevidrio.Name = "btnreportevidrio"
        Me.btnreportevidrio.Size = New System.Drawing.Size(144, 53)
        Me.btnreportevidrio.TabIndex = 9
        Me.btnreportevidrio.Text = "Reporte de Vidrios"
        Me.btnreportevidrio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreportevidrio.UseVisualStyleBackColor = True
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Madenet_v00.My.Resources.Resources._81518
        Me.PictureBox3.Location = New System.Drawing.Point(109, 74)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(49, 52)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 8
        Me.PictureBox3.TabStop = False
        '
        'btnreportealuminio
        '
        Me.btnreportealuminio.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreportealuminio.ForeColor = System.Drawing.Color.Blue
        Me.btnreportealuminio.Location = New System.Drawing.Point(14, 74)
        Me.btnreportealuminio.Name = "btnreportealuminio"
        Me.btnreportealuminio.Size = New System.Drawing.Size(144, 52)
        Me.btnreportealuminio.TabIndex = 7
        Me.btnreportealuminio.Text = "Reporte de Aluminio"
        Me.btnreportealuminio.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreportealuminio.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btnaccesorios)
        Me.Panel1.Controls.Add(Me.btnvidrio)
        Me.Panel1.Controls.Add(Me.btnaluminio)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1061, 88)
        Me.Panel1.TabIndex = 7
        '
        'btnaccesorios
        '
        Me.btnaccesorios.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btnaccesorios.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnaccesorios.ForeColor = System.Drawing.Color.Black
        Me.btnaccesorios.Location = New System.Drawing.Point(646, 10)
        Me.btnaccesorios.Name = "btnaccesorios"
        Me.btnaccesorios.Size = New System.Drawing.Size(110, 65)
        Me.btnaccesorios.TabIndex = 2
        Me.btnaccesorios.Text = "Accesorios"
        Me.btnaccesorios.UseVisualStyleBackColor = False
        '
        'btnvidrio
        '
        Me.btnvidrio.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btnvidrio.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnvidrio.ForeColor = System.Drawing.Color.Black
        Me.btnvidrio.Location = New System.Drawing.Point(501, 10)
        Me.btnvidrio.Name = "btnvidrio"
        Me.btnvidrio.Size = New System.Drawing.Size(110, 65)
        Me.btnvidrio.TabIndex = 1
        Me.btnvidrio.Text = "Vidrio"
        Me.btnvidrio.UseVisualStyleBackColor = False
        '
        'btnaluminio
        '
        Me.btnaluminio.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btnaluminio.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnaluminio.ForeColor = System.Drawing.Color.Black
        Me.btnaluminio.Location = New System.Drawing.Point(344, 10)
        Me.btnaluminio.Name = "btnaluminio"
        Me.btnaluminio.Size = New System.Drawing.Size(110, 65)
        Me.btnaluminio.TabIndex = 0
        Me.btnaluminio.Text = "Aluminio"
        Me.btnaluminio.UseVisualStyleBackColor = False
        '
        'dashboardinventario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1061, 547)
        Me.Controls.Add(Me.panelcontenedor)
        Me.Controls.Add(Me.panelsubmenu)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "dashboardinventario"
        Me.Text = "dashboardinventario"
        Me.panelsubmenu.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelcontenedor As Panel
    Friend WithEvents panelsubmenu As Panel
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnreporteaccesorios As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnreportevidrio As Button
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents btnreportealuminio As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnaccesorios As Button
    Friend WithEvents btnvidrio As Button
    Friend WithEvents btnaluminio As Button
End Class
