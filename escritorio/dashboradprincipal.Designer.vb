<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmdasprincipal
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmdasprincipal))
        Me.lblnumerol = New System.Windows.Forms.Label()
        Me.btnfacturar = New System.Windows.Forms.Button()
        Me.btnconfigurar = New System.Windows.Forms.Button()
        Me.btncotizar = New System.Windows.Forms.Button()
        Me.btninventario = New System.Windows.Forms.Button()
        Me.panelmenu = New System.Windows.Forms.Panel()
        Me.PictureBox6 = New System.Windows.Forms.PictureBox()
        Me.PictureBox5 = New System.Windows.Forms.PictureBox()
        Me.PictureBox4 = New System.Windows.Forms.PictureBox()
        Me.PictureBox3 = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.panelcontenedor = New System.Windows.Forms.Panel()
        Me.panelmenu.SuspendLayout()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblnumerol
        '
        Me.lblnumerol.AutoSize = True
        Me.lblnumerol.Font = New System.Drawing.Font("Microsoft Sans Serif", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblnumerol.ForeColor = System.Drawing.Color.White
        Me.lblnumerol.Location = New System.Drawing.Point(56, 119)
        Me.lblnumerol.Name = "lblnumerol"
        Me.lblnumerol.Size = New System.Drawing.Size(30, 31)
        Me.lblnumerol.TabIndex = 10
        Me.lblnumerol.Text = "0"
        '
        'btnfacturar
        '
        Me.btnfacturar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnfacturar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnfacturar.Location = New System.Drawing.Point(4, 303)
        Me.btnfacturar.Name = "btnfacturar"
        Me.btnfacturar.Size = New System.Drawing.Size(120, 41)
        Me.btnfacturar.TabIndex = 5
        Me.btnfacturar.Text = "Facturar"
        Me.btnfacturar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnfacturar.UseVisualStyleBackColor = True
        '
        'btnconfigurar
        '
        Me.btnconfigurar.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnconfigurar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnconfigurar.Location = New System.Drawing.Point(0, 362)
        Me.btnconfigurar.Name = "btnconfigurar"
        Me.btnconfigurar.Size = New System.Drawing.Size(134, 41)
        Me.btnconfigurar.TabIndex = 4
        Me.btnconfigurar.Text = "Configuración"
        Me.btnconfigurar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnconfigurar.UseVisualStyleBackColor = True
        '
        'btncotizar
        '
        Me.btncotizar.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncotizar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btncotizar.Location = New System.Drawing.Point(2, 246)
        Me.btncotizar.Name = "btncotizar"
        Me.btncotizar.Size = New System.Drawing.Size(120, 41)
        Me.btncotizar.TabIndex = 3
        Me.btncotizar.Text = "Cotizar"
        Me.btncotizar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btncotizar.UseVisualStyleBackColor = True
        '
        'btninventario
        '
        Me.btninventario.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btninventario.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btninventario.Location = New System.Drawing.Point(12, 184)
        Me.btninventario.Name = "btninventario"
        Me.btninventario.Size = New System.Drawing.Size(111, 41)
        Me.btninventario.TabIndex = 2
        Me.btninventario.Text = "Inventario"
        Me.btninventario.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btninventario.UseVisualStyleBackColor = True
        '
        'panelmenu
        '
        Me.panelmenu.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(70, Byte), Integer), CType(CType(106, Byte), Integer))
        Me.panelmenu.Controls.Add(Me.lblnumerol)
        Me.panelmenu.Controls.Add(Me.PictureBox6)
        Me.panelmenu.Controls.Add(Me.PictureBox5)
        Me.panelmenu.Controls.Add(Me.PictureBox4)
        Me.panelmenu.Controls.Add(Me.PictureBox3)
        Me.panelmenu.Controls.Add(Me.btnfacturar)
        Me.panelmenu.Controls.Add(Me.btnconfigurar)
        Me.panelmenu.Controls.Add(Me.btncotizar)
        Me.panelmenu.Controls.Add(Me.btninventario)
        Me.panelmenu.Controls.Add(Me.PictureBox1)
        Me.panelmenu.Dock = System.Windows.Forms.DockStyle.Left
        Me.panelmenu.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.panelmenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.panelmenu.Location = New System.Drawing.Point(0, 0)
        Me.panelmenu.Name = "panelmenu"
        Me.panelmenu.Size = New System.Drawing.Size(150, 522)
        Me.panelmenu.TabIndex = 3
        '
        'PictureBox6
        '
        Me.PictureBox6.Image = Global.Madenet_v00.My.Resources.Resources._1147944
        Me.PictureBox6.Location = New System.Drawing.Point(4, 303)
        Me.PictureBox6.Name = "PictureBox6"
        Me.PictureBox6.Size = New System.Drawing.Size(40, 41)
        Me.PictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox6.TabIndex = 9
        Me.PictureBox6.TabStop = False
        '
        'PictureBox5
        '
        Me.PictureBox5.Image = Global.Madenet_v00.My.Resources.Resources.configuracion
        Me.PictureBox5.Location = New System.Drawing.Point(1, 362)
        Me.PictureBox5.Name = "PictureBox5"
        Me.PictureBox5.Size = New System.Drawing.Size(41, 41)
        Me.PictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox5.TabIndex = 8
        Me.PictureBox5.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.Image = Global.Madenet_v00.My.Resources.Resources.cotizador
        Me.PictureBox4.Location = New System.Drawing.Point(2, 246)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(40, 41)
        Me.PictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox4.TabIndex = 7
        Me.PictureBox4.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.Image = Global.Madenet_v00.My.Resources.Resources.inventario
        Me.PictureBox3.Location = New System.Drawing.Point(3, 184)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(40, 41)
        Me.PictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox3.TabIndex = 6
        Me.PictureBox3.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Madenet_v00.My.Resources.Resources.logo
        Me.PictureBox1.Location = New System.Drawing.Point(36, 12)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(86, 74)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'panelcontenedor
        '
        Me.panelcontenedor.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.panelcontenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelcontenedor.Location = New System.Drawing.Point(150, 0)
        Me.panelcontenedor.Name = "panelcontenedor"
        Me.panelcontenedor.Size = New System.Drawing.Size(981, 522)
        Me.panelcontenedor.TabIndex = 5
        '
        'frmdasprincipal
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1131, 522)
        Me.Controls.Add(Me.panelcontenedor)
        Me.Controls.Add(Me.panelmenu)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmdasprincipal"
        Me.Text = "Madenet"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.panelmenu.ResumeLayout(False)
        Me.panelmenu.PerformLayout()
        CType(Me.PictureBox6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lblnumerol As Label
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents btnfacturar As Button
    Friend WithEvents btnconfigurar As Button
    Friend WithEvents btncotizar As Button
    Friend WithEvents btninventario As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents panelmenu As Panel
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents panelcontenedor As Panel
End Class
