<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmadmin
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
        Me.GroupBoxConfUsuarios = New System.Windows.Forms.GroupBox()
        Me.dgvUSERS = New System.Windows.Forms.DataGridView()
        Me.btnmodificar = New System.Windows.Forms.Button()
        Me.btneliminar = New System.Windows.Forms.Button()
        Me.btnLC = New System.Windows.Forms.Button()
        Me.btnUpdate = New System.Windows.Forms.Button()
        Me.btnAgregarUser = New System.Windows.Forms.Button()
        Me.lblPermisos = New System.Windows.Forms.Label()
        Me.ComboBoxPermisos = New System.Windows.Forms.ComboBox()
        Me.txtBoxUser = New System.Windows.Forms.TextBox()
        Me.lblPass = New System.Windows.Forms.Label()
        Me.txtboxPW = New System.Windows.Forms.TextBox()
        Me.lblNombre = New System.Windows.Forms.Label()
        Me.txtboxName = New System.Windows.Forms.TextBox()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.txtboxLastname = New System.Windows.Forms.TextBox()
        Me.lblastname = New System.Windows.Forms.Label()
        Me.txtboxID = New System.Windows.Forms.TextBox()
        Me.lblID = New System.Windows.Forms.Label()
        Me.GroupBoxConfUsuarios.SuspendLayout()
        CType(Me.dgvUSERS, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.White
        Me.Label1.Location = New System.Drawing.Point(406, 31)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(258, 25)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Configuración Usuarios"
        '
        'GroupBoxConfUsuarios
        '
        Me.GroupBoxConfUsuarios.Controls.Add(Me.dgvUSERS)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.btnmodificar)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.btneliminar)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.btnLC)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.btnUpdate)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.btnAgregarUser)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.lblPermisos)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.ComboBoxPermisos)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.txtBoxUser)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.lblPass)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.txtboxPW)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.lblNombre)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.txtboxName)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.lblUser)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.txtboxLastname)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.lblastname)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.txtboxID)
        Me.GroupBoxConfUsuarios.Controls.Add(Me.lblID)
        Me.GroupBoxConfUsuarios.Location = New System.Drawing.Point(25, 60)
        Me.GroupBoxConfUsuarios.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.GroupBoxConfUsuarios.Name = "GroupBoxConfUsuarios"
        Me.GroupBoxConfUsuarios.Padding = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.GroupBoxConfUsuarios.Size = New System.Drawing.Size(998, 473)
        Me.GroupBoxConfUsuarios.TabIndex = 7
        Me.GroupBoxConfUsuarios.TabStop = False
        Me.GroupBoxConfUsuarios.Text = "Configuracion de Usuarios"
        '
        'dgvUSERS
        '
        Me.dgvUSERS.AllowUserToAddRows = False
        Me.dgvUSERS.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Silver
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.Color.White
        Me.dgvUSERS.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvUSERS.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUSERS.BackgroundColor = System.Drawing.Color.Gray
        Me.dgvUSERS.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvUSERS.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken
        Me.dgvUSERS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Gray
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvUSERS.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvUSERS.Location = New System.Drawing.Point(491, 42)
        Me.dgvUSERS.Margin = New System.Windows.Forms.Padding(4)
        Me.dgvUSERS.Name = "dgvUSERS"
        Me.dgvUSERS.ReadOnly = True
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvUSERS.RowHeadersDefaultCellStyle = DataGridViewCellStyle3
        Me.dgvUSERS.Size = New System.Drawing.Size(498, 238)
        Me.dgvUSERS.TabIndex = 79
        '
        'btnmodificar
        '
        Me.btnmodificar.BackColor = System.Drawing.Color.LawnGreen
        Me.btnmodificar.ForeColor = System.Drawing.Color.Black
        Me.btnmodificar.Location = New System.Drawing.Point(305, 143)
        Me.btnmodificar.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btnmodificar.Name = "btnmodificar"
        Me.btnmodificar.Size = New System.Drawing.Size(162, 54)
        Me.btnmodificar.TabIndex = 40
        Me.btnmodificar.Text = "Modificar"
        Me.btnmodificar.UseVisualStyleBackColor = False
        Me.btnmodificar.Visible = False
        '
        'btneliminar
        '
        Me.btneliminar.BackColor = System.Drawing.Color.Red
        Me.btneliminar.ForeColor = System.Drawing.Color.Black
        Me.btneliminar.Location = New System.Drawing.Point(305, 79)
        Me.btneliminar.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btneliminar.Name = "btneliminar"
        Me.btneliminar.Size = New System.Drawing.Size(162, 55)
        Me.btneliminar.TabIndex = 39
        Me.btneliminar.Text = "Borrar Usuario"
        Me.btneliminar.UseVisualStyleBackColor = False
        Me.btneliminar.Visible = False
        '
        'btnLC
        '
        Me.btnLC.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnLC.ForeColor = System.Drawing.Color.Black
        Me.btnLC.Location = New System.Drawing.Point(10, 397)
        Me.btnLC.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btnLC.Name = "btnLC"
        Me.btnLC.Size = New System.Drawing.Size(162, 44)
        Me.btnLC.TabIndex = 37
        Me.btnLC.Text = "Nuevo Registro"
        Me.btnLC.UseVisualStyleBackColor = False
        '
        'btnUpdate
        '
        Me.btnUpdate.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.btnUpdate.ForeColor = System.Drawing.Color.Black
        Me.btnUpdate.Location = New System.Drawing.Point(659, 299)
        Me.btnUpdate.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btnUpdate.Name = "btnUpdate"
        Me.btnUpdate.Size = New System.Drawing.Size(163, 66)
        Me.btnUpdate.TabIndex = 36
        Me.btnUpdate.Text = "Actualizar"
        Me.btnUpdate.UseVisualStyleBackColor = False
        '
        'btnAgregarUser
        '
        Me.btnAgregarUser.BackColor = System.Drawing.Color.Lime
        Me.btnAgregarUser.ForeColor = System.Drawing.Color.Black
        Me.btnAgregarUser.Location = New System.Drawing.Point(223, 396)
        Me.btnAgregarUser.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.btnAgregarUser.Name = "btnAgregarUser"
        Me.btnAgregarUser.Size = New System.Drawing.Size(162, 48)
        Me.btnAgregarUser.TabIndex = 6
        Me.btnAgregarUser.Text = "Agregar Usuario"
        Me.btnAgregarUser.UseVisualStyleBackColor = False
        '
        'lblPermisos
        '
        Me.lblPermisos.AutoSize = True
        Me.lblPermisos.Location = New System.Drawing.Point(58, 343)
        Me.lblPermisos.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblPermisos.Name = "lblPermisos"
        Me.lblPermisos.Size = New System.Drawing.Size(85, 18)
        Me.lblPermisos.TabIndex = 34
        Me.lblPermisos.Text = "Permisos:"
        '
        'ComboBoxPermisos
        '
        Me.ComboBoxPermisos.FormattingEnabled = True
        Me.ComboBoxPermisos.Items.AddRange(New Object() {"1", "2", "3", "4"})
        Me.ComboBoxPermisos.Location = New System.Drawing.Point(155, 339)
        Me.ComboBoxPermisos.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.ComboBoxPermisos.Name = "ComboBoxPermisos"
        Me.ComboBoxPermisos.Size = New System.Drawing.Size(64, 26)
        Me.ComboBoxPermisos.TabIndex = 5
        '
        'txtBoxUser
        '
        Me.txtBoxUser.Location = New System.Drawing.Point(122, 246)
        Me.txtBoxUser.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtBoxUser.Name = "txtBoxUser"
        Me.txtBoxUser.Size = New System.Drawing.Size(164, 24)
        Me.txtBoxUser.TabIndex = 3
        '
        'lblPass
        '
        Me.lblPass.AutoSize = True
        Me.lblPass.Location = New System.Drawing.Point(23, 287)
        Me.lblPass.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblPass.Name = "lblPass"
        Me.lblPass.Size = New System.Drawing.Size(88, 18)
        Me.lblPass.TabIndex = 31
        Me.lblPass.Text = "Password:"
        '
        'txtboxPW
        '
        Me.txtboxPW.Location = New System.Drawing.Point(122, 282)
        Me.txtboxPW.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtboxPW.MaxLength = 64
        Me.txtboxPW.Name = "txtboxPW"
        Me.txtboxPW.PasswordChar = Global.Microsoft.VisualBasic.ChrW(36)
        Me.txtboxPW.Size = New System.Drawing.Size(164, 24)
        Me.txtboxPW.TabIndex = 4
        '
        'lblNombre
        '
        Me.lblNombre.AutoSize = True
        Me.lblNombre.Location = New System.Drawing.Point(33, 179)
        Me.lblNombre.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New System.Drawing.Size(73, 18)
        Me.lblNombre.TabIndex = 29
        Me.lblNombre.Text = "Nombre:"
        '
        'txtboxName
        '
        Me.txtboxName.Location = New System.Drawing.Point(122, 174)
        Me.txtboxName.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtboxName.Name = "txtboxName"
        Me.txtboxName.Size = New System.Drawing.Size(164, 24)
        Me.txtboxName.TabIndex = 1
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Location = New System.Drawing.Point(33, 252)
        Me.lblUser.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(72, 18)
        Me.lblUser.TabIndex = 27
        Me.lblUser.Text = "Usuario:"
        '
        'txtboxLastname
        '
        Me.txtboxLastname.Location = New System.Drawing.Point(122, 210)
        Me.txtboxLastname.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtboxLastname.Name = "txtboxLastname"
        Me.txtboxLastname.Size = New System.Drawing.Size(164, 24)
        Me.txtboxLastname.TabIndex = 2
        '
        'lblastname
        '
        Me.lblastname.AutoSize = True
        Me.lblastname.Location = New System.Drawing.Point(33, 215)
        Me.lblastname.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblastname.Name = "lblastname"
        Me.lblastname.Size = New System.Drawing.Size(72, 18)
        Me.lblastname.TabIndex = 25
        Me.lblastname.Text = "Apellido:"
        '
        'txtboxID
        '
        Me.txtboxID.Enabled = False
        Me.txtboxID.Location = New System.Drawing.Point(55, 94)
        Me.txtboxID.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.txtboxID.Name = "txtboxID"
        Me.txtboxID.Size = New System.Drawing.Size(164, 24)
        Me.txtboxID.TabIndex = 24
        '
        'lblID
        '
        Me.lblID.AutoSize = True
        Me.lblID.Location = New System.Drawing.Point(13, 98)
        Me.lblID.Margin = New System.Windows.Forms.Padding(5, 0, 5, 0)
        Me.lblID.Name = "lblID"
        Me.lblID.Size = New System.Drawing.Size(26, 18)
        Me.lblID.TabIndex = 23
        Me.lblID.Text = "Id:"
        '
        'frmadmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 18.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ControlDarkDark
        Me.ClientSize = New System.Drawing.Size(1055, 556)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBoxConfUsuarios)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Margin = New System.Windows.Forms.Padding(5, 4, 5, 4)
        Me.Name = "frmadmin"
        Me.Text = "frmadmin"
        Me.GroupBoxConfUsuarios.ResumeLayout(False)
        Me.GroupBoxConfUsuarios.PerformLayout()
        CType(Me.dgvUSERS, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents GroupBoxConfUsuarios As GroupBox
    Friend WithEvents dgvUSERS As DataGridView
    Friend WithEvents btnmodificar As Button
    Friend WithEvents btneliminar As Button
    Friend WithEvents btnLC As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnAgregarUser As Button
    Friend WithEvents lblPermisos As Label
    Friend WithEvents ComboBoxPermisos As ComboBox
    Friend WithEvents txtBoxUser As TextBox
    Friend WithEvents lblPass As Label
    Friend WithEvents txtboxPW As TextBox
    Friend WithEvents lblNombre As Label
    Friend WithEvents txtboxName As TextBox
    Friend WithEvents lblUser As Label
    Friend WithEvents txtboxLastname As TextBox
    Friend WithEvents lblastname As Label
    Friend WithEvents txtboxID As TextBox
    Friend WithEvents lblID As Label
End Class
