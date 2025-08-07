Imports System.Security.Cryptography
Imports System.Text

Module PasswordHelper
    ' Hàm mã hóa mật khẩu bằng SHA-256
    Public Function HashPassword(password As String) As String
        Using sha256 As SHA256 = SHA256.Create()
            ' Mã hóa mật khẩu thành byte array
            Dim bytes As Byte() = sha256.ComputeHash(Encoding.UTF8.GetBytes(password))
            ' Chuyển byte array thành chuỗi hex và trả về
            Return BitConverter.ToString(bytes).Replace("-", "").ToLower()
        End Using
    End Function
End Module

