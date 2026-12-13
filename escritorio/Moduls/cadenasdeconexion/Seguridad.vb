Imports System.Security.Cryptography

' Contraseñas guardadas con PBKDF2 (SHA-256, sal aleatoria).
' Formato en la base: pbkdf2_sha256$iteraciones$sal_base64$hash_base64
Module Seguridad
    Private Const Iteraciones As Integer = 120000
    Private Const LargoSal As Integer = 16
    Private Const LargoHash As Integer = 32

    Function HashPassword(ByVal clave As String) As String
        Dim sal(LargoSal - 1) As Byte
        Using rng As New RNGCryptoServiceProvider()
            rng.GetBytes(sal)
        End Using
        Dim hash As Byte() = Derivar(clave, sal, Iteraciones)
        Return String.Format("pbkdf2_sha256${0}${1}${2}", Iteraciones, Convert.ToBase64String(sal), Convert.ToBase64String(hash))
    End Function

    Function VerificarPassword(ByVal clave As String, ByVal guardado As String) As Boolean
        If String.IsNullOrEmpty(guardado) Then Return False
        Dim partes As String() = guardado.Split("$"c)
        If partes.Length <> 4 OrElse partes(0) <> "pbkdf2_sha256" Then Return False
        Dim sal As Byte() = Convert.FromBase64String(partes(2))
        Dim esperado As Byte() = Convert.FromBase64String(partes(3))
        Dim calculado As Byte() = Derivar(clave, sal, CInt(partes(1)), esperado.Length)
        ' Comparación en tiempo constante
        Dim diferencia As Integer = esperado.Length Xor calculado.Length
        For i As Integer = 0 To Math.Min(esperado.Length, calculado.Length) - 1
            diferencia = diferencia Or (CInt(esperado(i)) Xor CInt(calculado(i)))
        Next
        Return diferencia = 0
    End Function

    Private Function Derivar(ByVal clave As String, ByVal sal As Byte(), ByVal vueltas As Integer, Optional ByVal largo As Integer = LargoHash) As Byte()
        Using pbkdf2 As New Rfc2898DeriveBytes(clave, sal, vueltas, HashAlgorithmName.SHA256)
            Return pbkdf2.GetBytes(largo)
        End Using
    End Function
End Module
