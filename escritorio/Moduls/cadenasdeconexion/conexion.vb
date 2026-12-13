Imports System.Configuration
Imports Npgsql

' Conexión a PostgreSQL.
' La cadena se toma, en este orden, de:
'   1. la variable de entorno MADENET_DB
'   2. la cadena "madenet" de App.config
' Así ninguna contraseña real queda escrita en el código.
Module conexion
    Public conex As NpgsqlConnection = New NpgsqlConnection()
    Public cadenaConexion As String = LeerCadenaConexion()

    Function LeerCadenaConexion() As String
        Dim desdeEntorno As String = Environment.GetEnvironmentVariable("MADENET_DB")
        If Not String.IsNullOrWhiteSpace(desdeEntorno) Then Return desdeEntorno
        Dim desdeConfig As ConnectionStringSettings = ConfigurationManager.ConnectionStrings("madenet")
        If desdeConfig IsNot Nothing Then Return desdeConfig.ConnectionString
        MessageBox.Show("Falta la cadena de conexión: defina la variable MADENET_DB o la cadena ""madenet"" en App.config.", "Madenet", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Return String.Empty
    End Function

    Sub establececonexion()
        Try
            conex.ConnectionString = cadenaConexion
            conex.Open()
            MessageBox.Show("Se conectó correctamente a la base de datos")
        Catch e As NpgsqlException
            MessageBox.Show("No se pudo conectar a la base de datos de PostgreSQL: " & e.Message)
        End Try
    End Sub

    ' Convierte el texto de las etiquetas de fecha de los reportes (por ejemplo "2024/05/31/") en una fecha.
    Function FechaDeTexto(ByVal texto As String) As Date
        Dim partes = System.Text.RegularExpressions.Regex.Matches(texto, "\d+")
        Return New Date(CInt(partes(0).Value), CInt(partes(1).Value), CInt(partes(2).Value))
    End Function

    ' Enlaces a los reportes que genera la parte web (carpeta web/ del repositorio)
    Public dominio As String = If(ConfigurationManager.AppSettings("UrlWeb"), "http://127.0.0.1:8000/")
    Public reporte As String = "reporte/"
    Public factura As String = "factura/ver/"
    Public cotizacion As String = "cotizacion/ver/"
    Public uplus As String = "/"
End Module
