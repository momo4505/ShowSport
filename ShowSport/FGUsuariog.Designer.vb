<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FGUsuariog
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FGUsuariog))
        Me.TextBoxNombre = New System.Windows.Forms.TextBox()
        Me.TextBoxApellido = New System.Windows.Forms.TextBox()
        Me.TextBoxEmail = New System.Windows.Forms.TextBox()
        Me.TextBoxDni = New System.Windows.Forms.TextBox()
        Me.TextBoxTelefono = New System.Windows.Forms.TextBox()
        Me.TextBoxUsuario = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.DTPFechaN = New System.Windows.Forms.DateTimePicker()
        Me.ButtonAgregar = New System.Windows.Forms.Button()
        Me.ButtonActualizar = New System.Windows.Forms.Button()
        Me.BLimpiar = New System.Windows.Forms.Button()
        Me.DataGridView = New System.Windows.Forms.DataGridView()
        Me.Nombre = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Apellido = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.dni = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.fecha_de_nacimiento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Eliminar = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.email = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.telefono = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.perfil = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.username = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.password = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.estado = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TextBoxPassword = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.CBActivo = New System.Windows.Forms.RadioButton()
        Me.CBNActivo = New System.Windows.Forms.RadioButton()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RadioButtonAdministrador = New System.Windows.Forms.RadioButton()
        Me.RadioButtonVendedor = New System.Windows.Forms.RadioButton()
        Me.BSalir = New System.Windows.Forms.Button()
        CType(Me.DataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'TextBoxNombre
        '
        Me.TextBoxNombre.Location = New System.Drawing.Point(118, 90)
        Me.TextBoxNombre.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxNombre.Name = "TextBoxNombre"
        Me.TextBoxNombre.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxNombre.TabIndex = 0
        '
        'TextBoxApellido
        '
        Me.TextBoxApellido.Location = New System.Drawing.Point(118, 137)
        Me.TextBoxApellido.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxApellido.Name = "TextBoxApellido"
        Me.TextBoxApellido.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxApellido.TabIndex = 1
        '
        'TextBoxEmail
        '
        Me.TextBoxEmail.Location = New System.Drawing.Point(117, 194)
        Me.TextBoxEmail.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxEmail.Name = "TextBoxEmail"
        Me.TextBoxEmail.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxEmail.TabIndex = 2
        '
        'TextBoxDni
        '
        Me.TextBoxDni.Location = New System.Drawing.Point(118, 246)
        Me.TextBoxDni.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxDni.Name = "TextBoxDni"
        Me.TextBoxDni.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxDni.TabIndex = 3
        '
        'TextBoxTelefono
        '
        Me.TextBoxTelefono.Location = New System.Drawing.Point(412, 153)
        Me.TextBoxTelefono.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxTelefono.Name = "TextBoxTelefono"
        Me.TextBoxTelefono.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxTelefono.TabIndex = 4
        '
        'TextBoxUsuario
        '
        Me.TextBoxUsuario.Location = New System.Drawing.Point(411, 217)
        Me.TextBoxUsuario.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxUsuario.Name = "TextBoxUsuario"
        Me.TextBoxUsuario.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxUsuario.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(114, 71)
        Me.Label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(59, 15)
        Me.Label1.TabIndex = 6
        Me.Label1.Text = "Nombre"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(114, 118)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 15)
        Me.Label2.TabIndex = 7
        Me.Label2.Text = "Apellido"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(113, 175)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 15)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Email"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(114, 227)
        Me.Label4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(31, 15)
        Me.Label4.TabIndex = 9
        Me.Label4.Text = "DNI"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(408, 134)
        Me.Label5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(63, 15)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Telefono"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(409, 71)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(144, 15)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Fecha de Nacimiento"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(407, 198)
        Me.Label7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(58, 15)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Usuario"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(114, 272)
        Me.Label8.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(52, 15)
        Me.Label8.TabIndex = 13
        Me.Label8.Text = "Estado"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(420, 246)
        Me.Label9.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(42, 15)
        Me.Label9.TabIndex = 14
        Me.Label9.Text = "Perfil"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(886, 9)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(111, 15)
        Me.Label10.TabIndex = 15
        Me.Label10.Text = "Gestion Usuario"
        '
        'DTPFechaN
        '
        Me.DTPFechaN.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DTPFechaN.Location = New System.Drawing.Point(413, 91)
        Me.DTPFechaN.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.DTPFechaN.Name = "DTPFechaN"
        Me.DTPFechaN.Size = New System.Drawing.Size(195, 23)
        Me.DTPFechaN.TabIndex = 18
        '
        'ButtonAgregar
        '
        Me.ButtonAgregar.BackColor = System.Drawing.SystemColors.HotTrack
        Me.ButtonAgregar.BackgroundImage = CType(resources.GetObject("ButtonAgregar.BackgroundImage"), System.Drawing.Image)
        Me.ButtonAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.ButtonAgregar.Cursor = System.Windows.Forms.Cursors.Default
        Me.ButtonAgregar.Location = New System.Drawing.Point(852, 65)
        Me.ButtonAgregar.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.ButtonAgregar.Name = "ButtonAgregar"
        Me.ButtonAgregar.Size = New System.Drawing.Size(110, 37)
        Me.ButtonAgregar.TabIndex = 22
        Me.ButtonAgregar.Text = "Agregar"
        Me.ButtonAgregar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.ButtonAgregar.UseVisualStyleBackColor = False
        '
        'ButtonActualizar
        '
        Me.ButtonActualizar.BackColor = System.Drawing.SystemColors.HotTrack
        Me.ButtonActualizar.Location = New System.Drawing.Point(852, 121)
        Me.ButtonActualizar.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.ButtonActualizar.Name = "ButtonActualizar"
        Me.ButtonActualizar.Size = New System.Drawing.Size(110, 27)
        Me.ButtonActualizar.TabIndex = 23
        Me.ButtonActualizar.Text = "Actualizar"
        Me.ButtonActualizar.UseVisualStyleBackColor = False
        '
        'BLimpiar
        '
        Me.BLimpiar.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BLimpiar.Location = New System.Drawing.Point(852, 175)
        Me.BLimpiar.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.BLimpiar.Name = "BLimpiar"
        Me.BLimpiar.Size = New System.Drawing.Size(110, 27)
        Me.BLimpiar.TabIndex = 25
        Me.BLimpiar.Text = "Limpiar"
        Me.BLimpiar.UseVisualStyleBackColor = False
        '
        'DataGridView
        '
        Me.DataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Nombre, Me.Apellido, Me.dni, Me.fecha_de_nacimiento, Me.Eliminar, Me.email, Me.telefono, Me.perfil, Me.username, Me.password, Me.estado})
        Me.DataGridView.Location = New System.Drawing.Point(53, 358)
        Me.DataGridView.Name = "DataGridView"
        Me.DataGridView.Size = New System.Drawing.Size(984, 150)
        Me.DataGridView.TabIndex = 26
        '
        'Nombre
        '
        Me.Nombre.HeaderText = "Nombre"
        Me.Nombre.Name = "Nombre"
        '
        'Apellido
        '
        Me.Apellido.HeaderText = "Apellido"
        Me.Apellido.Name = "Apellido"
        '
        'dni
        '
        Me.dni.HeaderText = "DNI"
        Me.dni.Name = "dni"
        '
        'fecha_de_nacimiento
        '
        Me.fecha_de_nacimiento.HeaderText = "Fecha de Nacimiento"
        Me.fecha_de_nacimiento.Name = "fecha_de_nacimiento"
        '
        'Eliminar
        '
        Me.Eliminar.HeaderText = "Eliminar"
        Me.Eliminar.Name = "Eliminar"
        Me.Eliminar.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Eliminar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        '
        'email
        '
        Me.email.HeaderText = "Email"
        Me.email.Name = "email"
        '
        'telefono
        '
        Me.telefono.HeaderText = "Telefono"
        Me.telefono.Name = "telefono"
        '
        'perfil
        '
        Me.perfil.HeaderText = "Perfil"
        Me.perfil.Name = "perfil"
        '
        'username
        '
        Me.username.HeaderText = "Usuario"
        Me.username.Name = "username"
        '
        'password
        '
        Me.password.HeaderText = "Contraseña"
        Me.password.Name = "password"
        '
        'estado
        '
        Me.estado.HeaderText = "Estado"
        Me.estado.Name = "estado"
        '
        'TextBoxPassword
        '
        Me.TextBoxPassword.Location = New System.Drawing.Point(581, 219)
        Me.TextBoxPassword.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TextBoxPassword.Name = "TextBoxPassword"
        Me.TextBoxPassword.Size = New System.Drawing.Size(132, 23)
        Me.TextBoxPassword.TabIndex = 27
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(578, 197)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(83, 15)
        Me.Label13.TabIndex = 28
        Me.Label13.Text = "Contraseña"
        '
        'CBActivo
        '
        Me.CBActivo.AutoSize = True
        Me.CBActivo.Location = New System.Drawing.Point(116, 299)
        Me.CBActivo.Name = "CBActivo"
        Me.CBActivo.Size = New System.Drawing.Size(66, 19)
        Me.CBActivo.TabIndex = 29
        Me.CBActivo.TabStop = True
        Me.CBActivo.Text = "Activo"
        Me.CBActivo.UseVisualStyleBackColor = True
        '
        'CBNActivo
        '
        Me.CBNActivo.AutoSize = True
        Me.CBNActivo.Location = New System.Drawing.Point(116, 333)
        Me.CBNActivo.Name = "CBNActivo"
        Me.CBNActivo.Size = New System.Drawing.Size(87, 19)
        Me.CBNActivo.TabIndex = 30
        Me.CBNActivo.TabStop = True
        Me.CBNActivo.Text = "No Activo"
        Me.CBNActivo.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.Transparent
        Me.GroupBox1.Controls.Add(Me.RadioButtonAdministrador)
        Me.GroupBox1.Controls.Add(Me.RadioButtonVendedor)
        Me.GroupBox1.Location = New System.Drawing.Point(413, 272)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(248, 72)
        Me.GroupBox1.TabIndex = 31
        Me.GroupBox1.TabStop = False
        '
        'RadioButtonAdministrador
        '
        Me.RadioButtonAdministrador.AutoSize = True
        Me.RadioButtonAdministrador.Location = New System.Drawing.Point(135, 32)
        Me.RadioButtonAdministrador.Name = "RadioButtonAdministrador"
        Me.RadioButtonAdministrador.Size = New System.Drawing.Size(118, 19)
        Me.RadioButtonAdministrador.TabIndex = 16
        Me.RadioButtonAdministrador.TabStop = True
        Me.RadioButtonAdministrador.Text = "Administrador"
        Me.RadioButtonAdministrador.UseVisualStyleBackColor = True
        '
        'RadioButtonVendedor
        '
        Me.RadioButtonVendedor.AutoSize = True
        Me.RadioButtonVendedor.Location = New System.Drawing.Point(10, 32)
        Me.RadioButtonVendedor.Name = "RadioButtonVendedor"
        Me.RadioButtonVendedor.Size = New System.Drawing.Size(88, 19)
        Me.RadioButtonVendedor.TabIndex = 15
        Me.RadioButtonVendedor.TabStop = True
        Me.RadioButtonVendedor.Text = "Vendedor"
        Me.RadioButtonVendedor.UseVisualStyleBackColor = True
        '
        'BSalir
        '
        Me.BSalir.BackColor = System.Drawing.SystemColors.Highlight
        Me.BSalir.Location = New System.Drawing.Point(872, 244)
        Me.BSalir.Name = "BSalir"
        Me.BSalir.Size = New System.Drawing.Size(75, 23)
        Me.BSalir.TabIndex = 32
        Me.BSalir.Text = "Volver"
        Me.BSalir.UseVisualStyleBackColor = False
        '
        'FGUsuariog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(1067, 534)
        Me.Controls.Add(Me.BSalir)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.CBNActivo)
        Me.Controls.Add(Me.CBActivo)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.TextBoxPassword)
        Me.Controls.Add(Me.DataGridView)
        Me.Controls.Add(Me.BLimpiar)
        Me.Controls.Add(Me.ButtonActualizar)
        Me.Controls.Add(Me.ButtonAgregar)
        Me.Controls.Add(Me.DTPFechaN)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBoxUsuario)
        Me.Controls.Add(Me.TextBoxTelefono)
        Me.Controls.Add(Me.TextBoxDni)
        Me.Controls.Add(Me.TextBoxEmail)
        Me.Controls.Add(Me.TextBoxApellido)
        Me.Controls.Add(Me.TextBoxNombre)
        Me.Font = New System.Drawing.Font("Arial Rounded MT Bold", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.Name = "FGUsuariog"
        Me.Text = "FGUsuariog"
        CType(Me.DataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBoxNombre As TextBox
    Friend WithEvents TextBoxApellido As TextBox
    Friend WithEvents TextBoxEmail As TextBox
    Friend WithEvents TextBoxDni As TextBox
    Friend WithEvents TextBoxTelefono As TextBox
    Friend WithEvents TextBoxUsuario As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents DTPFechaN As DateTimePicker
    Friend WithEvents ButtonAgregar As Button
    Friend WithEvents ButtonActualizar As Button
    Friend WithEvents BLimpiar As Button
    Friend WithEvents DataGridView As DataGridView
    Friend WithEvents TextBoxPassword As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents CBActivo As RadioButton
    Friend WithEvents CBNActivo As RadioButton
    Friend WithEvents Nombre As DataGridViewTextBoxColumn
    Friend WithEvents Apellido As DataGridViewTextBoxColumn
    Friend WithEvents dni As DataGridViewTextBoxColumn
    Friend WithEvents fecha_de_nacimiento As DataGridViewTextBoxColumn
    Friend WithEvents Eliminar As DataGridViewButtonColumn
    Friend WithEvents email As DataGridViewTextBoxColumn
    Friend WithEvents telefono As DataGridViewTextBoxColumn
    Friend WithEvents perfil As DataGridViewTextBoxColumn
    Friend WithEvents username As DataGridViewTextBoxColumn
    Friend WithEvents password As DataGridViewTextBoxColumn
    Friend WithEvents estado As DataGridViewTextBoxColumn
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadioButtonAdministrador As RadioButton
    Friend WithEvents RadioButtonVendedor As RadioButton
    Friend WithEvents BSalir As Button
End Class
