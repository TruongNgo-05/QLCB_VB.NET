Public Class Formdk
    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox1.Text = "admin"
        'TextBox2.Text = "admin123"
    End Sub
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs)
        TextBox1.ReadOnly = True
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs)
        'TextBox2.ReadOnly = True
    End Sub
End Class