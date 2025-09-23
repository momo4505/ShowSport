Imports System.ComponentModel
Imports System.Text.RegularExpressions
Public Class FGUsuariog
    'carga nombre y apellido

    Private Sub TextBoxNombre_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBoxNombre.KeyPress

        comprobarTexto(e)

    End Sub



    Private Sub TextBoxApellido_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBoxApellido.KeyPress
        comprobarTexto(e)
    End Sub

    Private Sub comprobarTexto(ByVal e As System.Windows.Forms.KeyPressEventArgs)
        If Char.IsLetter(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsSeparator(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Private Sub TextBoxDni_KeyPress(ByVal sender As System.Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBoxDni.KeyPress
        If Not IsNumeric(e.KeyChar) Then
            e.Handled = Not IsNumeric(e.KeyChar) And Not Char.IsControl(e.KeyChar)
        End If
    End Sub

    Function ComprobarPerfil() As String
        Dim perfil As String
        perfil = ""

        If RadioButtonAdministrador.Checked = "True" Then
            perfil = "Administrador"
        End If
        If RadioButtonVendedor.Checked = "True" Then
            perfil = "Vendedor"
        End If
        ComprobarPerfil = perfil
    End Function

    Function ComprobarEstado() As String
        Dim estado As String
        estado = ""

        If CBActivo.Checked = "True" Then
            estado = "Activo"
        End If
        If CBNActivo.Checked = "True" Then
            estado = "No Activo"
        End If
        ComprobarEstado = estado
    End Function

    Public Function IsValidEmail(ByVal TBRmail As String) As Boolean
        If TBRmail = String.Empty Then Return False
        ' Compruebo si el formato de la dirección es correcto.
        Dim re As Regex = New Regex("^[\w._%-]+@[\w.-]+\.[a-zA-Z]{2,4}$")
        Dim m As Match = re.Match(TBRmail)
        Return (m.Captures.Count <> 0)
    End Function

    Private Sub ButtonAgregar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ButtonAgregar.Click

        If IsValidEmail(LCase(TextBoxEmail.Text)) = False Then
            MessageBox.Show("Dirección de correo electronico no valida,   
                el correo debe tener el formato: nombre@dominio.com, " &
             " por favor seleccione un correo valido", "Validación de   
                correo electronico", MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation)
            TextBoxEmail.Focus()
            TextBoxEmail.SelectAll()
        End If

        Dim ask As Integer
        'controlo q no este vacio
        If String.IsNullOrWhiteSpace(TextBoxNombre.Text) Or String.IsNullOrWhiteSpace(TextBoxApellido.Text) Or String.IsNullOrWhiteSpace(TextBoxDni.Text) Or String.IsNullOrWhiteSpace(TextBoxTelefono.Text) Or String.IsNullOrWhiteSpace(TextBoxUsuario.Text) Or String.IsNullOrWhiteSpace(TextBoxPassword.Text) Then

            MsgBox("Debe completar todos los campos", 16, "Error")

        Else 'cargo los datos, al dar la opcion por si o no al poner si se guarda el valor 6 en ask ya que msgBox toma si por 6 y no por 7
            If MsgBox("¿Seguro que desea insertar un nuevo usuario?", 4 + 0 + 32, "Confirmar Insercción") = 7 Then
                '7 Es Falso'
                ask = 7
            Else
                '6 Es Verdadero'
                ask = 6
            End If

            If ask = 6 Then
                'PONE EN MAYUSCULA LA PRIMERA LETRA
                TextBoxNombre.Text = StrConv(TextBoxNombre.Text, VbStrConv.ProperCase)
                TextBoxApellido.Text = StrConv(TextBoxApellido.Text, VbStrConv.ProperCase)

                'AUMENTA EL TAMAÑO DE LA FILA
                DataGridView.RowTemplate.Height = 100


                Me.DataGridView.Rows.Add(TextBoxNombre.Text, TextBoxApellido.Text, TextBoxDni.Text, DTPFechaN.Text, "Eliminar", TextBoxEmail.Text, TextBoxTelefono.Text, ComprobarPerfil(), TextBoxUsuario.Text, TextBoxPassword.Text, ComprobarEstado())
                Nombre.DefaultCellStyle.Font = New Font("Monotype Corsiva", 15, FontStyle.Italic)
                Apellido.DefaultCellStyle.Font = New Font("Monotype Corsiva", 15, FontStyle.Italic)

            End If
        End If
    End Sub

    'boton elminar un cliente del datagridview
    Private Sub DataGridView_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles DataGridView.CellContentClick
        'Dim respuesta As MsgBoxResult

        'creo una variable de tipo entera
        Dim ask As Integer
        If MsgBox("Esta a punto de eliminar un cliente , Confirmar Eliminación?") = 7 Then
            ask = 7
        Else
            ask = 6
        End If
        'si dije si por 6 elimino el cliente
        If ask = 6 Then

            Dim cell As DataGridViewButtonCell = TryCast(DataGridView.CurrentCell, DataGridViewButtonCell)
            If cell IsNot Nothing Then 'Verifica que la celdas tengan informacion
                Dim bc As DataGridViewButtonColumn = TryCast(DataGridView.Columns(e.ColumnIndex),
                DataGridViewButtonColumn) 'Genero una variable que contiene el boton en el datagrid
                If bc IsNot Nothing Then
                    Dim s As String = Convert.ToString(cell.Value)
                    Select Case bc.Name
                        Case "Eliminar" 'Poner el nombre de la columna donde se desa dar un evento()
                            'aquí dentro poner las acciones cuando se precione el botón Eliminar'
                            'elimina la fila donde haces click
                            DataGridView.Rows.RemoveAt(e.RowIndex)
                    End Select
                End If
            End If
        End If
    End Sub

    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click
        FGerente.Show()
        Me.Close()

    End Sub
    Private Sub BLimpiar_Click(sender As Object, e As EventArgs) Handles BLimpiar.Click
        TextBoxNombre.Clear()
        TextBoxApellido.Clear()
        TextBoxEmail.Clear()
        TextBoxDni.Clear()
        TextBoxTelefono.Clear()

    End Sub


End Class