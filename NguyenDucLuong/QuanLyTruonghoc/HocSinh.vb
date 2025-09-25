Public Class HocSinh
    Public Property MaHS As String
    Public Property TenHS As String
    Public Property Lop As String

    Public Sub New()
    End Sub

    Public Sub New(ma As String, ten As String, lop As String)
        Me.MaHS = ma
        Me.TenHS = ten
        Me.Lop = lop
    End Sub
End Class
