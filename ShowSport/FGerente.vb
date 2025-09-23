

Public Class FGerente

    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click
        FInicio.Show()
        Me.Close()
        FInicio.LMensaje.Visible = False
    End Sub

    Private Sub BClientes_Click(sender As Object, e As EventArgs) Handles BClientes.Click
        MessageBox.Show("Funcionalidad en proceso")
        ' FRClienteg.Show()
        'Me.Hide()

    End Sub

    Private Sub BCCliente_Click(sender As Object, e As EventArgs) Handles BCCliente.Click
        MessageBox.Show("Funcionalidad en proceso")
        ' FCClienteg.Show()
        ' Me.Hide()

    End Sub

    Private Sub BCProductos_Click(sender As Object, e As EventArgs) Handles BProductos.Click
        MessageBox.Show("Funcionalidad en proceso")
        'FConsultaProductosg.Show()
        'Me.Hide()

    End Sub

    Private Sub BProductos_Click(sender As Object, e As EventArgs) Handles BProductos.Click
        MessageBox.Show("Funcionalidad en proceso")
        'FRProductos.Show()
        ' Me.Hide()
    End Sub

    Private Sub BInformes_Click(sender As Object, e As EventArgs) Handles BInformes.Click
        FIGerente.Show()
        Me.Close()

    End Sub

    Private Sub BCUsuario_Click(sender As Object, e As EventArgs) Handles BCUsuario.Click
        MessageBox.Show("Funcionalidad en proceso")
        'FCUsuariog.Show()
        'Me.Close()
    End Sub

    Private Sub BGUsuario_Click(sender As Object, e As EventArgs) Handles BGUsuario.Click
        FGUsuariog.Show()
        Me.Close()
    End Sub
    'muestro el nombre del usuariologeado
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Mostrar el nombre del usuario en la etiqueta
        'Label2.Text = UsuarioGlobal.Nombre
    End Sub

End Class