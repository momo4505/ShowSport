Imports System.ComponentModel
Imports System.Text.RegularExpressions
Imports System.Data.SqlClient


Public Class FGUsuariog
    Dim conexion As Conexion = New Conexion()
    Dim cn As New SqlConnection
    Private Sub FGUsuariog_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cn = New SqlConnection("Data Source=DESKTOP-TNA3D75\SQLEXPRESS;Initial Catalog=BaseDatosShowSport;Integrated Security=True")

        Mostrardatos()


    End Sub

    Private Sub Mostrardatos()
        Dim consulta As String = "select * from usuarios"
        Dim adaptador As New SqlDataAdapter(consulta, cn)
        Dim dt As New DataTable
        adaptador.Fill(dt)
        DGVUsuarios.DataSource = dt
        'For Each r As DataGridViewRow In DGVUsuarios.Rows


        ' If r.Cells("Estado").Value = "1" Then

        'r.DefaultCellStyle.BackColor = Color.Green
        'ElseIf r.Cells("Estado").Value = "0" Then
        '  r.DefaultCellStyle.BackColor = Color.Red
        '   End If


        '  Next
    End Sub


    Private Sub CBAdministrador_Click(sender As Object, e As EventArgs) Handles CBAdministrador.Click
        CBAdministrador.Checked = True
        If CBVendedor.Checked = True Then
            CBVendedor.Checked = False
        End If
    End Sub

    Private Sub CBVendedor_Click(sender As Object, e As EventArgs) Handles CBVendedor.Click
        CBVendedor.Checked = True
        If CBAdministrador.Checked = True Then
            CBAdministrador.Checked = False
        End If
    End Sub



    Private Sub CBActivo_Click(sender As Object, e As EventArgs)
        CBActivo.Checked = True
        If CBNActivo.Checked = True Then
            CBNActivo.Checked = False
        End If
    End Sub

    Private Sub CBNActivo_Click(sender As Object, e As EventArgs)
        CBNActivo.Checked = True
        If CBActivo.Checked = True Then
            CBActivo.Checked = False
        End If

    End Sub


    Private Sub BAgregar_Click(sender As Object, e As EventArgs) Handles BAgregar.Click
        conexion.Conectar()
        Dim estado As Boolean
        Dim perfil As Integer
        Dim pass As String = ""

        If CBActivo.Checked = True Then
            estado = True

        ElseIf CBNActivo.Checked = True Then
            estado = False
        End If

        If CBAdministrador.Checked = True Then
            perfil = 1
        ElseIf CBVendedor.Checked = True Then
            perfil = 2
        End If

        If perfil = 2 Then
            pass = "vendedor"
        ElseIf perfil = 1 Then
            pass = "administrador"
        End If

        If IsValidEmail(LCase(TBEmail.Text)) = False Then
            MessageBox.Show("Dirección de correo electronico no valida,   
                el correo debe tener el formato: nombre@dominio.com, " &
             " por favor seleccione un correo valido", "Validación de   
                correo electronico", MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation)
            TBEmail.Focus()
            TBEmail.SelectAll()
        End If

        Dim ExisteValor As Boolean = Me.DGVUsuarios.Rows.Cast(Of DataGridViewRow)().
        Any(Function(x) Convert.ToString(x.Cells("dni").Value) = TBDni.Text)



        If (TBNombre.Text <> "") And (TBApellido.Text <> "") And (TBEmail.Text <> "") And (TBDni.Text <> "") And (TBTelefono.Text <> "") And (IsValidEmail(TBEmail.Text) = True) And (TBDni.Text.Length = 8) And (TBTelefono.Text.Length <= 12) And (ExisteValor = False) Then
            'If Conexion.PersonaRegistrada(TBUsuario.Text) = False Then
            Dim fecha = CDate(DTPFechaN.Value)
            Dim agregar As String = ("insert into Usuarios values (" & perfil & ",
            '" & TBDni.Text & "',
            '" & TBNombre.Text & "',
            '" & TBApellido.Text & "',
            '" & TBEmail.Text & "',
            ' " & fecha & "',
            '" & TBTelefono.Text & "',
            '" & TBUsuario.Text & "',
            '" & pass & "',
            '" & estado & "')")
            If (conexion.Insertar(agregar)) Then
                MessageBox.Show("El Usuario ha sido registrado")
                Mostrardatos()
            Else
                MessageBox.Show("Error al agregar")
            End If


            TBNombre.Clear()
            TBApellido.Clear()
            TBEmail.Clear()
            TBDni.Clear()
            TBTelefono.Clear()
            TBUsuario.Clear()
            CBAdministrador.Checked = True
            CBVendedor.Checked = False
            CBActivo.Checked = True
            CBNActivo.Checked = False
            CBAdministrador.Checked = True
            CBVendedor.Checked = False

        Else
            MsgBox("Verificar datos que sean correctos")
        End If

        If ExisteValor Then
            MessageBox.Show("Ya se registro un usuario con ese dni")
        End If

        If TBDni.Text = Me.DGVUsuarios.CurrentRow.Cells(4).Value Then
            MsgBox("Ya se registro un cliente con el mismo DNI")

        End If

        For Each r As DataGridViewRow In DGVUsuarios.Rows


            If r.Cells("Estado").Value = True Then

                r.DefaultCellStyle.BackColor = Color.Green
            ElseIf r.Cells("Estado").Value = False Then
                r.DefaultCellStyle.BackColor = Color.Red

            End If
        Next

        'End If

    End Sub

    Private Sub BSalir_Click(sender As Object, e As EventArgs) Handles BSalir.Click
        FGerente.Show()
        Me.Close()

    End Sub

    'Private Sub DGVUsuarios_Click(sender As Object, e As EventArgs) Handles DGVUsuarios.Click
    ' Dim ide As Integer = DGVUsuarios.CurrentRow().Cells(0).Value
    ' Dim usuario As Usuarios = AccesoShowSport.MostrarInfoUsuarios(ide)



    'CBAdministrador.Enabled = True
    'TBNombre.Text = usuario.nombre
    'BApellido.Text = usuario.apellido
    ' TBEmail.Text = usuario.email
    'TBDni.Text = usuario.dni_usuario
    'DTPFechaN.Value = usuario.fechaN
    'TBTelefono.Text = usuario.telefono
    'TBUsuario.Text = usuario.usuario
    'If usuario.baja = "A" Then
    '   CBActivo.Checked = True
    '  CBNActivo.Checked = False
    'ElseIf usuario.baja = "N" Then
    '   CBNActivo.Checked = True
    '  CBActivo.Checked = False
    ' End If
    'If usuario.id_perfil = 10 Then
    '    CBVendedor.Checked = True
    '   CBAdministrador.Checked = False
    ' ElseIf usuario.id_perfil = 11 Then
    '    CBAdministrador.Checked = True
    '   CBVendedor.Checked = False
    'End If

    '    End Sub



    Public Function IsValidEmail(ByVal TBRmail As String) As Boolean
        If TBRmail = String.Empty Then Return False
        ' Compruebo si el formato de la dirección es correcto.
        Dim re As Regex = New Regex("^[\w._%-]+@[\w.-]+\.[a-zA-Z]{2,4}$")
        Dim m As Match = re.Match(TBRmail)
        Return (m.Captures.Count <> 0)
    End Function

    Private Sub BActualizar_Click(sender As Object, e As EventArgs) Handles BActualizar.Click
        Dim ide As Integer = DGVUsuarios.CurrentRow().Cells(0).Value
        Dim contra As String = DGVUsuarios.CurrentRow().Cells(10).Value
        Dim estado As Boolean
        Dim perfil As Integer

        If CBActivo.Checked = True Then
            estado = True

        ElseIf CBNActivo.Checked = True Then
            estado = False
        End If

        If CBAdministrador.Checked = True Then
            perfil = 1
        ElseIf CBVendedor.Checked = True Then
            perfil = 2
        End If
        Dim actualizar As String = ("update Usuarios set id_perfil =" & perfil & ",
            dni='" & TBDni.Text & "',
            nombre='" & TBNombre.Text & "',
            apellido='" & TBApellido.Text & "',
            email='" & TBEmail.Text & "',
            fec_nac='" & DTPFechaN.Value & "',
            telefono='" & TBTelefono.Text & "',
            username='" & TBUsuario.Text & "',
            contraseña='" & contra & "',
            estado='" & estado & "')")
        If (Conexion.Actualizar(actualizar)) Then
            MessageBox.Show("El Usuario ha sido actualizado")
            Mostrardatos()
        Else
            MessageBox.Show("Error al actualizar")
        End If


        Mostrardatos()


        TBNombre.Clear()
        TBApellido.Clear()
        TBEmail.Clear()
        TBDni.Clear()
        TBTelefono.Clear()
        CBVendedor.Checked = True
        CBActivo.Checked = True
        CBNActivo.Checked = False
        CBAdministrador.Checked = True
        CBVendedor.Checked = False
    End Sub

    Private Sub BLimpiar_Click(sender As Object, e As EventArgs) Handles BLimpiar.Click
        TBNombre.Clear()
        TBApellido.Clear()
        TBEmail.Clear()
        TBDni.Clear()
        TBTelefono.Clear()
        CBVendedor.Checked = True
        CBActivo.Checked = True
        CBNActivo.Checked = False
        CBAdministrador.Checked = True
        CBVendedor.Checked = False
    End Sub


End Class