<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FInicio
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FInicio))
        Me.TBUsuario = New System.Windows.Forms.TextBox()
        Me.TBPass = New System.Windows.Forms.TextBox()
        Me.BIngresar = New System.Windows.Forms.Button()
        Me.LUsuario = New System.Windows.Forms.Label()
        Me.LPass = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.LMensaje = New System.Windows.Forms.Label()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TBUsuario
        '
        Me.TBUsuario.Location = New System.Drawing.Point(256, 211)
        Me.TBUsuario.Name = "TBUsuario"
        Me.TBUsuario.Size = New System.Drawing.Size(154, 20)
        Me.TBUsuario.TabIndex = 0
        '
        'TBPass
        '
        Me.TBPass.Location = New System.Drawing.Point(256, 285)
        Me.TBPass.Name = "TBPass"
        Me.TBPass.Size = New System.Drawing.Size(154, 20)
        Me.TBPass.TabIndex = 1
        '
        'BIngresar
        '
        Me.BIngresar.BackColor = System.Drawing.SystemColors.Highlight
        Me.BIngresar.Font = New System.Drawing.Font("Arial Rounded MT Bold", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BIngresar.Location = New System.Drawing.Point(290, 363)
        Me.BIngresar.Name = "BIngresar"
        Me.BIngresar.Size = New System.Drawing.Size(88, 34)
        Me.BIngresar.TabIndex = 2
        Me.BIngresar.Text = "LOGIN"
        Me.BIngresar.UseVisualStyleBackColor = False
        '
        'LUsuario
        '
        Me.LUsuario.AutoSize = True
        Me.LUsuario.Font = New System.Drawing.Font("Comic Sans MS", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LUsuario.Location = New System.Drawing.Point(298, 185)
        Me.LUsuario.Name = "LUsuario"
        Me.LUsuario.Size = New System.Drawing.Size(67, 23)
        Me.LUsuario.TabIndex = 3
        Me.LUsuario.Text = "Usuario"
        '
        'LPass
        '
        Me.LPass.AutoSize = True
        Me.LPass.Font = New System.Drawing.Font("Arial Rounded MT Bold", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LPass.Location = New System.Drawing.Point(287, 264)
        Me.LPass.Name = "LPass"
        Me.LPass.Size = New System.Drawing.Size(102, 18)
        Me.LPass.TabIndex = 4
        Me.LPass.Text = "Contraseña"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(144, 62)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(375, 82)
        Me.PictureBox1.TabIndex = 5
        Me.PictureBox1.TabStop = False
        '
        'LMensaje
        '
        Me.LMensaje.AutoSize = True
        Me.LMensaje.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LMensaje.ForeColor = System.Drawing.Color.OrangeRed
        Me.LMensaje.Location = New System.Drawing.Point(265, 328)
        Me.LMensaje.Name = "LMensaje"
        Me.LMensaje.Size = New System.Drawing.Size(136, 20)
        Me.LMensaje.TabIndex = 6
        Me.LMensaje.Text = "Datos Incorrectos"
        Me.LMensaje.Visible = False
        '
        'FInicio
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), System.Drawing.Image)
        Me.ClientSize = New System.Drawing.Size(664, 450)
        Me.Controls.Add(Me.LMensaje)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.LPass)
        Me.Controls.Add(Me.LUsuario)
        Me.Controls.Add(Me.BIngresar)
        Me.Controls.Add(Me.TBPass)
        Me.Controls.Add(Me.TBUsuario)
        Me.Name = "FInicio"
        Me.Text = "Show Sport"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TBUsuario As TextBox
    Friend WithEvents TBPass As TextBox
    Friend WithEvents BIngresar As Button
    Friend WithEvents LUsuario As Label
    Friend WithEvents LPass As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents LMensaje As Label
End Class
