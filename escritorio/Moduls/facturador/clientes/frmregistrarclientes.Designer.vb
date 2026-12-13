<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmregistrarclientes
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
        Me.lblid = New System.Windows.Forms.Label()
        Me.btnmodificar = New System.Windows.Forms.Button()
        Me.btn_salir = New System.Windows.Forms.Button()
        Me.txtboxdireccion = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.txtboxnumerotel2 = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtboxnumerotel1 = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtboxcorreoelectronico = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cmbtipocedula = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtboxnumerocedula = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtboxnamecliente = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.btnregistar = New System.Windows.Forms.Button()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'lblid
        '
        Me.lblid.AutoSize = True
        Me.lblid.Location = New System.Drawing.Point(278, 64)
        Me.lblid.Name = "lblid"
        Me.lblid.Size = New System.Drawing.Size(20, 16)
        Me.lblid.TabIndex = 56
        Me.lblid.Text = "id"
        Me.lblid.Visible = False
        '
        'btnmodificar
        '
        Me.btnmodificar.Location = New System.Drawing.Point(133, 391)
        Me.btnmodificar.Name = "btnmodificar"
        Me.btnmodificar.Size = New System.Drawing.Size(98, 32)
        Me.btnmodificar.TabIndex = 55
        Me.btnmodificar.Text = "Modificar Cliente"
        Me.btnmodificar.UseVisualStyleBackColor = True
        Me.btnmodificar.Visible = False
        '
        'btn_salir
        '
        Me.btn_salir.BackColor = System.Drawing.Color.Red
        Me.btn_salir.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_salir.ForeColor = System.Drawing.Color.White
        Me.btn_salir.Location = New System.Drawing.Point(323, 12)
        Me.btn_salir.Name = "btn_salir"
        Me.btn_salir.Size = New System.Drawing.Size(34, 31)
        Me.btn_salir.TabIndex = 54
        Me.btn_salir.Text = "X"
        Me.btn_salir.UseVisualStyleBackColor = False
        '
        'txtboxdireccion
        '
        Me.txtboxdireccion.Location = New System.Drawing.Point(70, 292)
        Me.txtboxdireccion.Multiline = True
        Me.txtboxdireccion.Name = "txtboxdireccion"
        Me.txtboxdireccion.Size = New System.Drawing.Size(257, 93)
        Me.txtboxdireccion.TabIndex = 43
        Me.txtboxdireccion.Visible = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(24, 276)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(77, 16)
        Me.Label8.TabIndex = 53
        Me.Label8.Text = "Dirección:"
        Me.Label8.Visible = False
        '
        'txtboxnumerotel2
        '
        Me.txtboxnumerotel2.Location = New System.Drawing.Point(180, 243)
        Me.txtboxnumerotel2.Name = "txtboxnumerotel2"
        Me.txtboxnumerotel2.Size = New System.Drawing.Size(118, 22)
        Me.txtboxnumerotel2.TabIndex = 42
        Me.txtboxnumerotel2.Visible = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(24, 246)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(147, 16)
        Me.Label7.TabIndex = 52
        Me.Label7.Text = "Numero de teléfono:"
        Me.Label7.Visible = False
        '
        'txtboxnumerotel1
        '
        Me.txtboxnumerotel1.Location = New System.Drawing.Point(180, 217)
        Me.txtboxnumerotel1.Name = "txtboxnumerotel1"
        Me.txtboxnumerotel1.Size = New System.Drawing.Size(118, 22)
        Me.txtboxnumerotel1.TabIndex = 41
        Me.txtboxnumerotel1.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(24, 220)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(118, 16)
        Me.Label6.TabIndex = 51
        Me.Label6.Text = "Numero Celular:"
        Me.Label6.Visible = False
        '
        'txtboxcorreoelectronico
        '
        Me.txtboxcorreoelectronico.Location = New System.Drawing.Point(164, 191)
        Me.txtboxcorreoelectronico.Name = "txtboxcorreoelectronico"
        Me.txtboxcorreoelectronico.Size = New System.Drawing.Size(181, 22)
        Me.txtboxcorreoelectronico.TabIndex = 40
        Me.txtboxcorreoelectronico.Visible = False
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(24, 194)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(139, 16)
        Me.Label5.TabIndex = 50
        Me.Label5.Text = "Correo electrónico:"
        Me.Label5.Visible = False
        '
        'cmbtipocedula
        '
        Me.cmbtipocedula.FormattingEnabled = True
        Me.cmbtipocedula.Items.AddRange(New Object() {"Física", "Jurídica", "Extranjera"})
        Me.cmbtipocedula.Location = New System.Drawing.Point(152, 97)
        Me.cmbtipocedula.Name = "cmbtipocedula"
        Me.cmbtipocedula.Size = New System.Drawing.Size(121, 24)
        Me.cmbtipocedula.TabIndex = 49
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(24, 100)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(116, 16)
        Me.Label4.TabIndex = 48
        Me.Label4.Text = "Tipo de cédula:"
        '
        'txtboxnumerocedula
        '
        Me.txtboxnumerocedula.Location = New System.Drawing.Point(164, 133)
        Me.txtboxnumerocedula.Name = "txtboxnumerocedula"
        Me.txtboxnumerocedula.Size = New System.Drawing.Size(120, 22)
        Me.txtboxnumerocedula.TabIndex = 38
        Me.txtboxnumerocedula.Visible = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(24, 136)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(138, 16)
        Me.Label3.TabIndex = 47
        Me.Label3.Text = "Numero de cédula:"
        Me.Label3.Visible = False
        '
        'txtboxnamecliente
        '
        Me.txtboxnamecliente.Location = New System.Drawing.Point(117, 165)
        Me.txtboxnamecliente.Name = "txtboxnamecliente"
        Me.txtboxnamecliente.Size = New System.Drawing.Size(181, 22)
        Me.txtboxnamecliente.TabIndex = 39
        Me.txtboxnamecliente.Visible = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 168)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(66, 16)
        Me.Label1.TabIndex = 46
        Me.Label1.Text = "Nombre:"
        Me.Label1.Visible = False
        '
        'btnregistar
        '
        Me.btnregistar.Location = New System.Drawing.Point(117, 403)
        Me.btnregistar.Name = "btnregistar"
        Me.btnregistar.Size = New System.Drawing.Size(132, 40)
        Me.btnregistar.TabIndex = 44
        Me.btnregistar.Text = "Registrar Cliente"
        Me.btnregistar.UseVisualStyleBackColor = True
        Me.btnregistar.Visible = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(66, 30)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(215, 20)
        Me.Label2.TabIndex = 45
        Me.Label2.Text = "Registrando un nuevo cliente"
        '
        'frmregistrarclientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(369, 464)
        Me.Controls.Add(Me.lblid)
        Me.Controls.Add(Me.btnmodificar)
        Me.Controls.Add(Me.btn_salir)
        Me.Controls.Add(Me.txtboxdireccion)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtboxnumerotel2)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtboxnumerotel1)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtboxcorreoelectronico)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.cmbtipocedula)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtboxnumerocedula)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtboxnamecliente)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnregistar)
        Me.Controls.Add(Me.Label2)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmregistrarclientes"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmregistrarclientes"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblid As Label
    Friend WithEvents btnmodificar As Button
    Friend WithEvents btn_salir As Button
    Friend WithEvents txtboxdireccion As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtboxnumerotel2 As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtboxnumerotel1 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtboxcorreoelectronico As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents cmbtipocedula As ComboBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtboxnumerocedula As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtboxnamecliente As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnregistar As Button
    Friend WithEvents Label2 As Label
End Class
