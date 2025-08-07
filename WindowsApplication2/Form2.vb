Public Class Form2
    Dim isFirstClick As Boolean = True
    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        gandata(dtcb, "Select*from HANHKHACH ")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles bt1.Click
        gandata(dtcb, "Select*from HANHKHACH ")
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles bt2.Click
        gandata(dtcb, "Select*from SANBAY ")
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles bt3.Click
        gandata(dtcb, "Select*from VE ")
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles bt4.Click
        gandata(dtcb, "Select*from CHUYENBAY ")
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles bt5.Click
        End
    End Sub
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        If isFirstClick Then
            pc1.Visible = True
            pc2.Visible = True
            pc3.Visible = True
            pc4.Visible = True
            bt1.Visible = True
            bt2.Visible = True
            bt3.Visible = True
            bt4.Visible = True
            isFirstClick = False
        Else
            isFirstClick = True
            pc1.Visible = False
            pc2.Visible = False
            pc3.Visible = False
            pc4.Visible = False
            bt1.Visible = False
            bt2.Visible = False
            bt3.Visible = False
            bt4.Visible = False
            gandata(dtcb, "Select*from HANHKHACH ")
        End If
    End Sub

    Private Sub dtsv_CellMouseClick(sender As Object, e As DataGridViewCellMouseEventArgs) Handles dtcb.CellMouseClick
        Dim row As DataGridViewRow
        Dim vt As DataGridViewCellMouseEventArgs
        If dtcb.RowCount <= 0 Then Exit Sub
        If (e.RowIndex >= 0) Then
            vt = e
            row = dtcb.Rows(e.RowIndex)
            tbid.Text = row.Cells(0).Value.ToString()
            Tbthk.Text = row.Cells(1).Value.ToString()
            tbhc.Text = row.Cells(2).Value.ToString()
            tbns.Text = row.Cells(3).Value.ToString()
            tbqt.Text = row.Cells(4).Value.ToString()

        End If
    End Sub
    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Dim strsql As String
        strsql = "INSERT INTO HANHKHACH (TENHK, HOCHIEU, NS, QUOCTICH) VALUES ('"
        strsql += Tbthk.Text + "', '"
        strsql += tbhc.Text + "', '"
        strsql += tbns.Text + "', '"
        strsql += tbqt.Text + "')"
        thsql(strsql)
        MessageBox.Show("✅ Cập nhật thành công!")
        gandata(dtcb, "SELECT * FROM HANHKHACH")
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Dim strsql As String
        strsql = "UPDATE HANHKHACH SET "
        strsql += "TENHK = '" + Tbthk.Text + "', "
        strsql += "HOCHIEU = '" + tbhc.Text + "', "
        strsql += "NS = '" + tbns.Text + "', "
        strsql += "QUOCTICH = '" + tbqt.Text + "' "
        strsql += "WHERE IDHK = '" + tbid.Text + "'"
        thsql(strsql)
        MessageBox.Show("✅ Cập nhật thành công!")
        gandata(dtcb, "SELECT * FROM HANHKHACH")
    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Dim strsql As String
        strsql = "DELETE FROM HANHKHACH "
        strsql += "WHERE IDHK = '" + tbid.Text + "'"
        thsql(strsql)
        MessageBox.Show("✅ Cập nhật thành công!")
        gandata(dtcb, "SELECT * FROM HANHKHACH")
    End Sub
End Class