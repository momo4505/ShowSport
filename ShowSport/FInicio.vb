Imports System.Data.SqlClient

Public Class FInicio
    Dim conexion As Conexion = New Conexion()



    Private Sub FInicio_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'conexion.Conectar()
        LUsuario.BackColor = Color.Transparent
        LPass.BackColor = Color.Transparent

    End Sub

    Private Sub BIngresar_Click(sender As Object, e As EventArgs) Handles BIngresar.Click

        Try
            conexion.Conectar()
            'If conexion.PersonaRegistrada(TBUsuario.Text) = True Then
            Dim contra As String = conexion.contrasena(TBUsuario.Text)
                If contra.Equals(TBPass.Text) = True Then
                    Me.Hide()
                    If conexion.ConsultarPerfilUsuario(TBUsuario.Text) = 1 Then
                        FAdministrador.Show()
                    ElseIf conexion.ConsultarPerfilUsuario(TBUsuario.Text) = 2 Then
                        FVendedor.Show()
                    Else
                        FGerente.Show()
                    End If
                Else
                    MsgBox("contraseña invalida", MsgBoxStyle.Critical)
                End If
            'Else
            'MsgBox("El usuario: " + TBUsuario.Text + "no se encuentra registrado")
            'End If

        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
        TBUsuario.Clear()
        TBPass.Clear()




    End Sub


End Class
