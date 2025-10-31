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
        Me.TBNombre = New System.Windows.Forms.TextBox()
        Me.TBApellido = New System.Windows.Forms.TextBox()
        Me.TBEmail = New System.Windows.Forms.TextBox()
        Me.TBDni = New System.Windows.Forms.TextBox()
        Me.TBTelefono = New System.Windows.Forms.TextBox()
        Me.TBUsuario = New System.Windows.Forms.TextBox()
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
        Me.BAgregar = New System.Windows.Forms.Button()
        Me.BActualizar = New System.Windows.Forms.Button()
        Me.BLimpiar = New System.Windows.Forms.Button()
        Me.DGVUsuarios = New System.Windows.Forms.DataGridView()
        Me.BSalir = New System.Windows.Forms.Button()
        Me.CBActivo = New System.Windows.Forms.CheckBox()
        Me.CBNActivo = New System.Windows.Forms.CheckBox()
        Me.CBAdministrador = New System.Windows.Forms.CheckBox()
        Me.CBVendedor = New System.Windows.Forms.CheckBox()
        CType(Me.DGVUsuarios, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TBNombre
        '
        Me.TBNombre.Location = New System.Drawing.Point(118, 90)
        Me.TBNombre.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TBNombre.Name = "TBNombre"
        Me.TBNombre.Size = New System.Drawing.Size(132, 23)
        Me.TBNombre.TabIndex = 0
        '
        'TBApellido
        '
        Me.TBApellido.Location = New System.Drawing.Point(118, 137)
        Me.TBApellido.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TBApellido.Name = "TBApellido"
        Me.TBApellido.Size = New System.Drawing.Size(132, 23)
        Me.TBApellido.TabIndex = 1
        '
        'TBEmail
        '
        Me.TBEmail.Location = New System.Drawing.Point(117, 194)
        Me.TBEmail.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TBEmail.Name = "TBEmail"
        Me.TBEmail.Size = New System.Drawing.Size(132, 23)
        Me.TBEmail.TabIndex = 2
        '
        'TBDni
        '
        Me.TBDni.Location = New System.Drawing.Point(118, 246)
        Me.TBDni.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TBDni.Name = "TBDni"
        Me.TBDni.Size = New System.Drawing.Size(132, 23)
        Me.TBDni.TabIndex = 3
        '
        'TBTelefono
        '
        Me.TBTelefono.Location = New System.Drawing.Point(412, 153)
        Me.TBTelefono.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TBTelefono.Name = "TBTelefono"
        Me.TBTelefono.Size = New System.Drawing.Size(132, 23)
        Me.TBTelefono.TabIndex = 4
        '
        'TBUsuario
        '
        Me.TBUsuario.Location = New System.Drawing.Point(411, 217)
        Me.TBUsuario.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.TBUsuario.Name = "TBUsuario"
        Me.TBUsuario.Size = New System.Drawing.Size(132, 23)
        Me.TBUsuario.TabIndex = 5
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
        'BAgregar
        '
        Me.BAgregar.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BAgregar.BackgroundImage = CType(resources.GetObject("BAgregar.BackgroundImage"), System.Drawing.Image)
        Me.BAgregar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BAgregar.Cursor = System.Windows.Forms.Cursors.Default
        Me.BAgregar.Location = New System.Drawing.Point(852, 65)
        Me.BAgregar.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.BAgregar.Name = "BAgregar"
        Me.BAgregar.Size = New System.Drawing.Size(110, 37)
        Me.BAgregar.TabIndex = 22
        Me.BAgregar.Text = "Agregar"
        Me.BAgregar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BAgregar.UseVisualStyleBackColor = False
        '
        'BActualizar
        '
        Me.BActualizar.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BActualizar.Location = New System.Drawing.Point(852, 121)
        Me.BActualizar.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.BActualizar.Name = "BActualizar"
        Me.BActualizar.Size = New System.Drawing.Size(110, 27)
        Me.BActualizar.TabIndex = 23
        Me.BActualizar.Text = "Actualizar"
        Me.BActualizar.UseVisualStyleBackColor = False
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
        'DGVUsuarios
        '
        Me.DGVUsuarios.AllowUserToAddRows = False
        Me.DGVUsuarios.AllowUserToDeleteRows = False
        Me.DGVUsuarios.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DGVUsuarios.Location = New System.Drawing.Point(53, 358)
        Me.DGVUsuarios.Name = "DGVUsuarios"
        Me.DGVUsuarios.ReadOnly = True
        Me.DGVUsuarios.Size = New System.Drawing.Size(742, 150)
        Me.DGVUsuarios.TabIndex = 26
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
        'CBActivo
        '
        Me.CBActivo.AutoSize = True
        Me.CBActivo.Location = New System.Drawing.Point(116, 304)
        Me.CBActivo.Name = "CBActivo"
        Me.CBActivo.Size = New System.Drawing.Size(67, 19)
        Me.CBActivo.TabIndex = 33
        Me.CBActivo.Text = "Activo"
        Me.CBActivo.UseVisualStyleBackColor = True
        '
        'CBNActivo
        '
        Me.CBNActivo.AutoSize = True
        Me.CBNActivo.Location = New System.Drawing.Point(116, 333)
        Me.CBNActivo.Name = "CBNActivo"
        Me.CBNActivo.Size = New System.Drawing.Size(88, 19)
        Me.CBNActivo.TabIndex = 34
        Me.CBNActivo.Text = "No Activo"
        Me.CBNActivo.UseVisualStyleBackColor = True
        '
        'CBAdministrador
        '
        Me.CBAdministrador.AutoSize = True
        Me.CBAdministrador.Location = New System.Drawing.Point(413, 272)
        Me.CBAdministrador.Name = "CBAdministrador"
        Me.CBAdministrador.Size = New System.Drawing.Size(119, 19)
        Me.CBAdministrador.TabIndex = 35
        Me.CBAdministrador.Text = "Administrador"
        Me.CBAdministrador.UseVisualStyleBackColor = True
        '
        'CBVendedor
        '
        Me.CBVendedor.AutoSize = True
        Me.CBVendedor.Location = New System.Drawing.Point(536, 271)
        Me.CBVendedor.Name = "CBVendedor"
        Me.CBVendedor.Size = New System.Drawing.Size(89, 19)
        Me.CBVendedor.TabIndex = 36
        Me.CBVendedor.Text = "Vendedor"
        Me.CBVendedor.UseVisualStyleBackColor = True
        '
        'FGUsuariog
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 15.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(1067, 534)
        Me.Controls.Add(Me.CBVendedor)
        Me.Controls.Add(Me.CBAdministrador)
        Me.Controls.Add(Me.CBNActivo)
        Me.Controls.Add(Me.CBActivo)
        Me.Controls.Add(Me.BSalir)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.DGVUsuarios)
        Me.Controls.Add(Me.BLimpiar)
        Me.Controls.Add(Me.BActualizar)
        Me.Controls.Add(Me.BAgregar)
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
        Me.Controls.Add(Me.TBUsuario)
        Me.Controls.Add(Me.TBTelefono)
        Me.Controls.Add(Me.TBDni)
        Me.Controls.Add(Me.TBEmail)
        Me.Controls.Add(Me.TBApellido)
        Me.Controls.Add(Me.TBNombre)
        Me.Font = New System.Drawing.Font("Arial Rounded MT Bold", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 3, 4, 3)
        Me.Name = "FGUsuariog"
        Me.Text = "FGUsuariog"
        CType(Me.DGVUsuarios, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TBNombre As TextBox
    Friend WithEvents TBApellido As TextBox
    Friend WithEvents TBEmail As TextBox
    Friend WithEvents TBDni As TextBox
    Friend WithEvents TBTelefono As TextBox
    Friend WithEvents TBUsuario As TextBox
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
    Friend WithEvents BAgregar As Button
    Friend WithEvents BActualizar As Button
    Friend WithEvents BLimpiar As Button
    Friend WithEvents DGVUsuarios As DataGridView
    Friend WithEvents BSalir As Button
    Friend WithEvents CBActivo As CheckBox
    Friend WithEvents CBNActivo As CheckBox
    Friend WithEvents CBAdministrador As CheckBox
    Friend WithEvents CBVendedor As CheckBox
End Class
