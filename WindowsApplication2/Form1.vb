Public Class Form1
    Private Sub TextBox1_Enter(sender As Object, e As EventArgs) Handles tb1.Enter
        If tb1.Text = " Username" Then
            tb1.Text = ""
            tb1.ForeColor = Color.Black
        End If
    End Sub

    Private Sub TextBox1_Leave(sender As Object, e As EventArgs) Handles tb1.Leave
        If tb1.Text = "" Then
            tb1.Text = " Username"
            tb1.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub tb2_Enter(sender As Object, e As EventArgs) Handles tb2.Enter
        If tb2.Text = " Password" Then
            tb2.Text = ""
            tb2.ForeColor = Color.Black
        End If
    End Sub

    Private Sub tb2_Leave(sender As Object, e As EventArgs) Handles tb2.Leave
        If tb2.Text = "" Then
            tb2.Text = " Password"
            tb2.ForeColor = Color.Gray
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Formdk As New Formdk
        Formdk.Show()
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked = False Then
            tb2.PasswordChar = "*"
        Else
            tb2.PasswordChar = ""
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs)
        CheckBox1.Checked = True
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If tb1.Text = "admin" And tb2.Text = "admin123" Then
            MessageBox.Show("đăng nhập thành công")
            Dim Form2 As New Form2
            Form2.Show()
            Me.Hide()
        Else
            MessageBox.Show("⚠️ đăng nhập thất bại")
            tb1.Text = ""
            tb2.Text = ""
        End If
    End Sub
    Private Sub tb1_KeyDown(sender As Object, e As KeyEventArgs) Handles tb1.KeyDown
        If e.KeyCode = Keys.Enter Then
            tb2.Focus()  ' Chuyển tiêu điểm sang TextBox2
            e.SuppressKeyPress = True ' Ngăn chặn tiếng beep khi nhấn Enter
        End If
        If e.KeyCode = Keys.Down Then
            tb2.Focus()  ' Chuyển tiêu điểm sang TextBox2
            e.SuppressKeyPress = True ' Ngăn chặn xử lý phím xuống thêm
        End If
    End Sub
    Private Sub tb2_KeyDown(sender As Object, e As KeyEventArgs) Handles tb2.KeyDown
        If e.KeyCode = Keys.Enter Then
            Button2.Focus()
            e.SuppressKeyPress = True ' Ngăn chặn tiếng beep khi nhấn Enter
        End If
        If e.KeyCode = Keys.Up Then
            tb1.Focus()  ' Chuyển tiêu điểm sang TextBox2
            e.SuppressKeyPress = True ' Ngăn chặn xử lý phím lên thêm
        End If
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label2.Text = TimeOfDay.ToString("hh:mm:sstt")
    End Sub
    Private Sub Form1_Load_1(sender As Object, e As EventArgs) Handles MyBase.Load
        Label3.Text = DateTime.Now.ToString("dd/MM/yyyy")
        CheckBox1.Checked = True
    End Sub


End Class
