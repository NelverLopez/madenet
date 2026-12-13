<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmsettingsgeneral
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
        Me.btnusers = New System.Windows.Forms.Button()
        Me.btncotizador = New System.Windows.Forms.Button()
        Me.btnfacturador = New System.Windows.Forms.Button()
        Me.btninventario = New System.Windows.Forms.Button()
        Me.panelcontenedor = New System.Windows.Forms.Panel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnusers
        '
        Me.btnusers.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btnusers.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnusers.ForeColor = System.Drawing.Color.Black
        Me.btnusers.Location = New System.Drawing.Point(638, 12)
        Me.btnusers.Name = "btnusers"
        Me.btnusers.Size = New System.Drawing.Size(110, 65)
        Me.btnusers.TabIndex = 4
        Me.btnusers.Text = "Usuarios"
        Me.btnusers.UseVisualStyleBackColor = False
        '
        'btncotizador
        '
        Me.btncotizador.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btncotizador.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncotizador.ForeColor = System.Drawing.Color.Black
        Me.btncotizador.Location = New System.Drawing.Point(485, 12)
        Me.btncotizador.Name = "btncotizador"
        Me.btncotizador.Size = New System.Drawing.Size(110, 65)
        Me.btncotizador.TabIndex = 3
        Me.btncotizador.Text = "Cotizador"
        Me.btncotizador.UseVisualStyleBackColor = False
        '
        'btnfacturador
        '
        Me.btnfacturador.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btnfacturador.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnfacturador.ForeColor = System.Drawing.Color.Black
        Me.btnfacturador.Location = New System.Drawing.Point(332, 12)
        Me.btnfacturador.Name = "btnfacturador"
        Me.btnfacturador.Size = New System.Drawing.Size(110, 65)
        Me.btnfacturador.TabIndex = 1
        Me.btnfacturador.Text = "Facturador"
        Me.btnfacturador.UseVisualStyleBackColor = False
        '
        'btninventario
        '
        Me.btninventario.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(172, Byte), Integer), CType(CType(46, Byte), Integer))
        Me.btninventario.Font = New System.Drawing.Font("Myanmar Text", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btninventario.ForeColor = System.Drawing.Color.Black
        Me.btninventario.Location = New System.Drawing.Point(175, 12)
        Me.btninventario.Name = "btninventario"
        Me.btninventario.Size = New System.Drawing.Size(110, 65)
        Me.btninventario.TabIndex = 0
        Me.btninventario.Text = "Inventario"
        Me.btninventario.UseVisualStyleBackColor = False
        '
        'panelcontenedor
        '
        Me.panelcontenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelcontenedor.Location = New System.Drawing.Point(0, 89)
        Me.panelcontenedor.Name = "panelcontenedor"
        Me.panelcontenedor.Size = New System.Drawing.Size(914, 434)
        Me.panelcontenedor.TabIndex = 9
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btnusers)
        Me.Panel1.Controls.Add(Me.btncotizador)
        Me.Panel1.Controls.Add(Me.btnfacturador)
        Me.Panel1.Controls.Add(Me.btninventario)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(914, 89)
        Me.Panel1.TabIndex = 8
        '
        'frmsettingsgeneral
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(914, 523)
        Me.Controls.Add(Me.panelcontenedor)
        Me.Controls.Add(Me.Panel1)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ButtonHighlight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmsettingsgeneral"
        Me.Text = "frmsettingsgeneral"
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnusers As Button
    Friend WithEvents btncotizador As Button
    Friend WithEvents btnfacturador As Button
    Friend WithEvents btninventario As Button
    Friend WithEvents panelcontenedor As Panel
    Friend WithEvents Panel1 As Panel
End Class
