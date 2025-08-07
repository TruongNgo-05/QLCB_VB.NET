Imports System.Data
Imports System.Data.SqlClient
Imports System.Windows.Forms
Module thuvien
    Public sql As String
    Public conn As SqlConnection
    Public cmd As SqlCommand
    Public Function ketnoi() As SqlConnection
        Dim maychu As String
        maychu = "Data Source=DESKTOP-SGIHPGS\SQLEXPRESS;Initial Catalog=QLCHUYENBAY;Integrated Security=True"

        conn = New SqlConnection(maychu)
        Return conn
    End Function
    Public Function dulieu(sql As String) As DataTable
        Dim da As SqlDataAdapter
        da = New SqlDataAdapter(sql, ketnoi())
        Dim dt As DataTable
        dt = New DataTable
        da.Fill(dt)
        Return (dt)
    End Function
    Public Function thsql(sql As String) As Boolean
        cmd = New SqlCommand(sql, ketnoi())
        Try
            If (conn.State <> ConnectionState.Open) Then conn.Open()
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            MessageBox.Show("Có lỗi: " & ex.Message)
            Return False
        Finally
            If (conn.State = ConnectionState.Open) Then conn.Close()
        End Try
    End Function

    Public Sub gandata(dtds As DataGridView, sql As String)
        dtds.DataSource = dulieu(sql)
    End Sub
End Module
