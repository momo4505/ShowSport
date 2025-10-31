Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms
Public Class Conexion
    Public conexion As SqlConnection = New SqlConnection("Data Source=DESKTOP-TNA3D75\SQLEXPRESS;Initial Catalog=BaseDatosShowSport;Integrated Security=True")
    Private cmb As SqlCommandBuilder
    Public ds As DataSet = New DataSet()
    Public da As SqlDataAdapter
    Public comando As SqlCommand
    Public dr As SqlDataReader
    Public dt As DataTable
    Public Sub Conectar()
        Try
            conexion.Open()
            MessageBox.Show("Conectado")
        Catch ex As Exception
            MessageBox.Show("Error al Conectar")
        Finally
            conexion.Close()
        End Try
    End Sub

    Public Sub Consulta(ByVal sql As String, ByVal tabla As String)
        conexion.Open()
        ds.Tables.Clear()
        da = New SqlDataAdapter(sql, conexion)
        cmb = New SqlCommandBuilder(da)
        da.Fill(ds, tabla)
        conexion.Close()

    End Sub
    Public Sub D_Listar_usuarios()
        conexion.Open()
        comando = New SqlCommand("sp_listar_usuarios", conexion)
        da = New SqlDataAdapter(comando)
        dt = New DataTable()
        da.Fill(dt)


    End Sub



    Function Insertar(ByVal sql)
        conexion.Open()
        comando = New SqlCommand(sql, conexion)
        Dim i As Integer = comando.ExecuteNonQuery()
        If (i > 0) Then
            Return True
        Else
            Return False
        End If


    End Function

    Function Actualizar(ByVal sql)
        conexion.Open()
        comando = New SqlCommand(sql, conexion)
        Dim i As Integer = comando.ExecuteNonQuery()
        If (i > 0) Then
            Return True
        Else
            Return False
        End If


    End Function

    'retorna true o false si el registro existe o no en la base de datos'
    Function PersonaRegistrada(ByVal user As String) As Boolean
        conexion.Open()
        Dim resultado As Boolean = False
        Try

            comando = New SqlCommand("Select from Usuarios where username='" & user & "'", conexion)
            dr = comando.ExecuteReader()
            If dr.Read Then
                resultado = True
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox("Error en el procedimiento" + ex.ToString)
        End Try
        Return resultado
        conexion.Close()

    End Function

    Function contrasena(ByVal nombreUsuario As String) As String
        conexion.Open()
        Dim resultado As String = ""
        Try
            comando = New SqlCommand("select contrasena from Usuarios where username ='" & nombreUsuario & "'", conexion)
            dr = comando.ExecuteReader()
            If dr.Read Then
                resultado = dr.Item("contrasena")
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
        Return resultado

    End Function
    Function ConsultarPerfilUsuario(ByVal nombreUsuario As String) As Integer

        Dim resultado As Integer
        Try

            comando = New SqlCommand("select id_perfil from Usuarios where username ='" & nombreUsuario & "'", conexion)
            dr = comando.ExecuteReader()
            If dr.Read Then
                resultado = CInt(dr.Item("id_perfil"))
            End If
            dr.Close()
        Catch ex As Exception
            MsgBox(ex.ToString)
        End Try
        Return resultado

    End Function
End Class
