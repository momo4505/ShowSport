Public Class FInicio

    Dim gerente As String = "Miguel"
    Dim pass_gerente As String = "1234"
    Dim administrador As String = "Marcos"
    Dim pass_administrador As String = "1234"
    Dim vendedor As String = "Juan"
    Dim pass_vendedor As String = "1234"

    Private Sub BIngresar_Click(sender As Object, e As EventArgs) Handles BIngresar.Click
        Dim usuario As String = TBUsuario.Text
        'guardamos elnombre del usuario
        Dim contraseña As String = TBPass.Text


        If usuario IsNot Nothing AndAlso TBUsuario.Text = gerente Or TBPass.Text = pass_gerente Or TBUsuario.Text = administrador Or TBPass.Text = pass_administrador Or TBUsuario.Text = vendedor Or TBPass.Text = pass_vendedor Then
            If usuario = vendedor And contraseña = pass_vendedor Then
                FVendedor.Show()
                ' Me.Hide()

            ElseIf usuario = administrador And contraseña = pass_administrador Then
                FAdministrador.Show()
                'Me.Hide()
            ElseIf usuario = gerente And contraseña = pass_gerente Then
                FGerente.Show()
                'Me.Hide()
            End If
        Else
            LMensaje.Visible = True
        End If

        TBUsuario.Clear()
        TBPass.Clear()
    End Sub


End Class
