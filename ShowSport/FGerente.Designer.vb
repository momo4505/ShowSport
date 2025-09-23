<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FGerente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FGerente))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.PictureBox2 = New System.Windows.Forms.PictureBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BSalir = New System.Windows.Forms.Button()
        Me.BInformes = New System.Windows.Forms.Button()
        Me.BCProductos = New System.Windows.Forms.Button()
        Me.BCCliente = New System.Windows.Forms.Button()
        Me.BProductos = New System.Windows.Forms.Button()
        Me.BGUsuario = New System.Windows.Forms.Button()
        Me.BCUsuario = New System.Windows.Forms.Button()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.BClientes = New System.Windows.Forms.Button()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Controls.Add(Me.PictureBox2)
        Me.Panel2.Location = New System.Drawing.Point(259, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(539, 497)
        Me.Panel2.TabIndex = 1
        '
        'PictureBox2
        '
        Me.PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), System.Drawing.Image)
        Me.PictureBox2.Location = New System.Drawing.Point(3, 107)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(526, 215)
        Me.PictureBox2.TabIndex = 2
        Me.PictureBox2.TabStop = False
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.Transparent
        Me.Panel1.Controls.Add(Me.Label12)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.BSalir)
        Me.Panel1.Controls.Add(Me.BInformes)
        Me.Panel1.Controls.Add(Me.BCProductos)
        Me.Panel1.Controls.Add(Me.BCCliente)
        Me.Panel1.Controls.Add(Me.BProductos)
        Me.Panel1.Controls.Add(Me.BGUsuario)
        Me.Panel1.Controls.Add(Me.BCUsuario)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Controls.Add(Me.BClientes)
        Me.Panel1.Location = New System.Drawing.Point(0, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(253, 497)
        Me.Panel1.TabIndex = 0
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(88, 107)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(66, 20)
        Me.Label12.TabIndex = 10
        Me.Label12.Text = "Label12"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(68, 66)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(105, 24)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Bienvenido"
        '
        'BSalir
        '
        Me.BSalir.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BSalir.BackgroundImage = CType(resources.GetObject("BSalir.BackgroundImage"), System.Drawing.Image)
        Me.BSalir.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BSalir.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BSalir.Location = New System.Drawing.Point(46, 448)
        Me.BSalir.Name = "BSalir"
        Me.BSalir.Size = New System.Drawing.Size(147, 34)
        Me.BSalir.TabIndex = 8
        Me.BSalir.Text = "Salir"
        Me.BSalir.UseVisualStyleBackColor = False
        '
        'BInformes
        '
        Me.BInformes.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BInformes.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BInformes.Location = New System.Drawing.Point(46, 410)
        Me.BInformes.Name = "BInformes"
        Me.BInformes.Size = New System.Drawing.Size(147, 32)
        Me.BInformes.TabIndex = 7
        Me.BInformes.Text = "Informes"
        Me.BInformes.UseVisualStyleBackColor = False
        '
        'BCProductos
        '
        Me.BCProductos.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BCProductos.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BCProductos.Location = New System.Drawing.Point(46, 369)
        Me.BCProductos.Name = "BCProductos"
        Me.BCProductos.Size = New System.Drawing.Size(147, 35)
        Me.BCProductos.TabIndex = 6
        Me.BCProductos.Text = "Consultar Productos"
        Me.BCProductos.UseVisualStyleBackColor = False
        '
        'BCCliente
        '
        Me.BCCliente.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BCCliente.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BCCliente.Location = New System.Drawing.Point(46, 328)
        Me.BCCliente.Name = "BCCliente"
        Me.BCCliente.Size = New System.Drawing.Size(147, 26)
        Me.BCCliente.TabIndex = 5
        Me.BCCliente.Text = "Consultar Cliente"
        Me.BCCliente.UseVisualStyleBackColor = False
        '
        'BProductos
        '
        Me.BProductos.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BProductos.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BProductos.Location = New System.Drawing.Point(46, 286)
        Me.BProductos.Name = "BProductos"
        Me.BProductos.Size = New System.Drawing.Size(147, 28)
        Me.BProductos.TabIndex = 4
        Me.BProductos.Text = "Gestion Productos"
        Me.BProductos.UseVisualStyleBackColor = False
        '
        'BGUsuario
        '
        Me.BGUsuario.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BGUsuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BGUsuario.Location = New System.Drawing.Point(46, 240)
        Me.BGUsuario.Name = "BGUsuario"
        Me.BGUsuario.Size = New System.Drawing.Size(147, 30)
        Me.BGUsuario.TabIndex = 3
        Me.BGUsuario.Text = "Gestion Usuarios"
        Me.BGUsuario.UseVisualStyleBackColor = False
        '
        'BCUsuario
        '
        Me.BCUsuario.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BCUsuario.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BCUsuario.Location = New System.Drawing.Point(46, 196)
        Me.BCUsuario.Name = "BCUsuario"
        Me.BCUsuario.Size = New System.Drawing.Size(147, 27)
        Me.BCUsuario.TabIndex = 2
        Me.BCUsuario.Text = "Consultar Usuarios"
        Me.BCUsuario.UseVisualStyleBackColor = False
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(12, 3)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(223, 60)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 1
        Me.PictureBox1.TabStop = False
        '
        'BClientes
        '
        Me.BClientes.BackColor = System.Drawing.SystemColors.HotTrack
        Me.BClientes.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BClientes.Location = New System.Drawing.Point(46, 142)
        Me.BClientes.Name = "BClientes"
        Me.BClientes.Size = New System.Drawing.Size(147, 28)
        Me.BClientes.TabIndex = 0
        Me.BClientes.Text = "Registrar Clientes"
        Me.BClientes.UseVisualStyleBackColor = False
        '
        'FGerente
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(800, 511)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Name = "FGerente"
        Me.Text = "FGerente"
        Me.Panel2.ResumeLayout(False)
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents BCUsuario As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents BClientes As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents BSalir As Button
    Friend WithEvents BInformes As Button
    Friend WithEvents BCProductos As Button
    Friend WithEvents BCCliente As Button
    Friend WithEvents BProductos As Button
    Friend WithEvents BGUsuario As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label1 As Label
End Class
