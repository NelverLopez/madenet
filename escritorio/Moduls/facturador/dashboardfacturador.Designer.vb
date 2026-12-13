<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class dashboardfacturador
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
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.btnvidrio = New System.Windows.Forms.Button()
        Me.btnaluminio = New System.Windows.Forms.Button()
        Me.panelcontenedor.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'panelcontenedor
        '
        Me.panelcontenedor.Controls.Add(Me.Panel1)
        Me.panelcontenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.panelcontenedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.panelcontenedor.ForeColor = System.Drawing.Color.White
        Me.panelcontenedor.Location = New System.Drawing.Point(0, 0)
        Me.panelcontenedor.Name = "panelcontenedor"
        Me.panelcontenedor.Size = New System.Drawing.Size(942, 467)
        Me.panelcontenedor.TabIndex = 7
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(199, Byte), Integer), CType(CType(51, Byte), Integer))
        Me.Panel1.Controls.Add(Me.btnvidrio)
        Me.Panel1.Controls.Add(Me.btnaluminio)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(0, 0)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(942, 89)
        Me.Panel1.TabIndex = 5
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
        Me.btnvidrio.Text = "Clientes"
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
        Me.btnaluminio.Text = "Facturar"
        Me.btnaluminio.UseVisualStyleBackColor = False
        '
        'dashboardfacturador
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(942, 467)
        Me.Controls.Add(Me.panelcontenedor)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "dashboardfacturador"
        Me.Text = "dashboardfacturador"
        Me.panelcontenedor.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents panelcontenedor As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnvidrio As Button
    Friend WithEvents btnaluminio As Button
End Class
