Option Explicit On
Option Strict On
Option Infer On

Imports System
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Security.Cryptography
Imports System.Linq
Imports System.Collections.Generic

Module Program
    Public ReadOnly Navy As Color = Color.FromArgb(15, 23, 42)
    Public ReadOnly Blue As Color = Color.FromArgb(37, 99, 235)
    Public ReadOnly Pale As Color = Color.FromArgb(241, 245, 249)
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New LoginForm())
    End Sub
    Public Function Connection() As SqlConnection
        Return New SqlConnection(ConfigurationManager.ConnectionStrings("FlightDb").ConnectionString)
    End Function
    Public Function Query(sql As String, ParamArray args() As SqlParameter) As DataTable
        Using cn As SqlConnection = Connection(), cmd As New SqlCommand(sql, cn), da As New SqlDataAdapter(cmd)
            cmd.Parameters.AddRange(args)
            Dim result As New DataTable()
            da.Fill(result)
            Return result
        End Using
    End Function
    Public Function P(name As String, value As Object) As SqlParameter
        Return New SqlParameter(name, If(value, DBNull.Value))
    End Function
    Public Function Hash(password As String, salt As String) As String
        Dim bytes = Enumerable.Range(0, salt.Length \ 2).Select(Function(i) Convert.ToByte(salt.Substring(i * 2, 2), 16)).ToArray()
        Using k As New Rfc2898DeriveBytes(password, bytes, 100000)
            Return BitConverter.ToString(k.GetBytes(32)).Replace("-", "").ToLowerInvariant()
        End Using
    End Function
    Public Function Btn(caption As String, Optional bg As Color = Nothing) As Button
        Dim b As New Button With {.Text = caption, .BackColor = If(bg.IsEmpty, Blue, bg), .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat, .Height = 40, .Width = 130, .Cursor = Cursors.Hand}
        b.FlatAppearance.BorderSize = 0
        Return b
    End Function
    Public Function L(caption As String, size As Single, Optional bold As Boolean = False) As Label
        Return New Label With {.Text = caption, .AutoSize = True, .Font = New Font("Segoe UI", size, If(bold, FontStyle.Bold, FontStyle.Regular)), .ForeColor = Navy}
    End Function
End Module

Public Class LoginForm
    Inherits Form
    Private ReadOnly user As New TextBox()
    Private ReadOnly pass As New TextBox With {.UseSystemPasswordChar = True}
    Public Sub New()
        Text = "Flight Management | Đăng nhập"
        Font = New Font("Segoe UI", 11)
        StartPosition = FormStartPosition.CenterScreen
        MinimumSize = New Size(600, 520)
        Size = New Size(900, 640)
        BackColor = Navy
        Dim panel As New Panel With {.Size = New Size(410, 400), .BackColor = Color.White}
        Controls.Add(panel)
        AddHandler Resize, Sub() panel.Location = New Point((ClientSize.Width - panel.Width) \ 2, (ClientSize.Height - panel.Height) \ 2)
        panel.Location = New Point((ClientSize.Width - panel.Width) \ 2, (ClientSize.Height - panel.Height) \ 2)
        Dim title = L("FLIGHT MANAGEMENT", 21, True)
        title.Location = New Point(30, 26)
        panel.Controls.Add(title)
        Dim subtitle = L("Đăng nhập hệ thống quản lý chuyến bay", 10)
        subtitle.Location = New Point(30, 72)
        panel.Controls.Add(subtitle)
        Dim u = L("Tên đăng nhập", 11)
        u.Location = New Point(30, 116)
        panel.Controls.Add(u)
        user.SetBounds(30, 145, 350, 36)
        panel.Controls.Add(user)
        Dim pw = L("Mật khẩu", 11)
        pw.Location = New Point(30, 195)
        panel.Controls.Add(pw)
        pass.SetBounds(30, 223, 350, 36)
        panel.Controls.Add(pass)
        Dim show As New CheckBox With {.Text = "Hiện mật khẩu", .AutoSize = True, .Location = New Point(30, 262)}
        AddHandler show.CheckedChanged, Sub() pass.UseSystemPasswordChar = Not show.Checked
        panel.Controls.Add(show)
        Dim login = Btn("ĐĂNG NHẬP")
        login.SetBounds(30, 307, 350, 48)
        panel.Controls.Add(login)
        AcceptButton = login
        AddHandler login.Click, AddressOf SignIn
    End Sub
    Private Sub SignIn(sender As Object, e As EventArgs)
        Try
            Dim dt = Query("SELECT Username,PasswordHash,Salt,Vaitro,IDHK FROM TAIKHOAN WHERE Username=@u AND HoatDong=1", P("@u", user.Text.Trim()))
            If dt.Rows.Count <> 1 OrElse Not String.Equals(Hash(pass.Text, CStr(dt.Rows(0)("Salt"))), CStr(dt.Rows(0)("PasswordHash")), StringComparison.Ordinal) Then
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.")
                Return
            End If
            Dim r = dt.Rows(0)
            Dim id As Integer = If(r.IsNull("IDHK"), 0, Convert.ToInt32(r("IDHK")))
            Hide()
            Try
                Using portal As New Portal(CStr(r("Username")), CStr(r("Vaitro")), id)
                    portal.ShowDialog()
                End Using
            Finally
                pass.Clear()
                Show()
            End Try
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Lỗi đăng nhập")
        End Try
    End Sub
End Class

Public Class Portal
    Inherits Form
    Private ReadOnly admin As Boolean
    Private ReadOnly customerId As Integer
    Private ReadOnly nav As New FlowLayoutPanel()
    Private ReadOnly body As New Panel()
    Private ReadOnly header As New Label()
    Private ReadOnly grid As New DataGridView()
    Private ReadOnly actions As New FlowLayoutPanel()
    Private ReadOnly search As New TextBox()
    Private current As String = ""
    Private source As DataTable
    Private ReadOnly names As New Dictionary(Of String, String) From {{"HANHKHACH", "Hành khách"}, {"SANBAY", "Sân bay"}, {"HANGHANGKHONG", "Hãng hàng không"}, {"MAYBAY", "Máy bay"}, {"CHUYENBAY", "Chuyến bay"}, {"HANGVE", "Hạng vé"}, {"GHE", "Ghế"}, {"DATVE", "Đặt vé"}, {"VE", "Vé máy bay"}, {"THANHTOAN", "Thanh toán"}, {"THONGBAO", "Thông báo"}, {"TAIKHOAN", "Tài khoản"}}
    Public Sub New(username As String, role As String, id As Integer)
        admin = role = "ADMIN"
        customerId = id
        Text = "Flight Management | " & role
        Font = New Font("Segoe UI", 10)
        WindowState = FormWindowState.Maximized
        MinimumSize = New Size(950, 600)
        BackColor = Pale
        nav.Dock = DockStyle.Left
        nav.Width = 220
        nav.BackColor = Navy
        nav.Padding = New Padding(12)
        nav.FlowDirection = FlowDirection.TopDown
        nav.WrapContents = False
        nav.AutoScroll = True
        Dim brand = L("FLIGHT / PORTAL", 15, True)
        brand.ForeColor = Color.White
        brand.Margin = New Padding(3, 14, 3, 20)
        nav.Controls.Add(brand)
        body.Dock = DockStyle.Fill
        body.Padding = New Padding(24)
        header.Text = role & "  /  " & username
        header.Dock = DockStyle.Top
        header.Height = 55
        header.BackColor = Color.White
        header.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        header.TextAlign = ContentAlignment.MiddleLeft
        Controls.Add(body)
        Controls.Add(header)
        Controls.Add(nav)
        MenuButton("Tổng quan", Sub() Dashboard())
        If admin Then
            For Each entry In names
                Dim key = entry.Key
                MenuButton(entry.Value, Sub() OpenPage(key))
            Next
        Else
            MenuButton("Hồ sơ cá nhân", Sub() OpenPage("HANHKHACH"))
            MenuButton("Chuyến bay", Sub() OpenPage("CHUYENBAY"))
            MenuButton("Vé của tôi", Sub() OpenPage("VE"))
            MenuButton("Đơn đặt vé", Sub() OpenPage("DATVE"))
            MenuButton("Thanh toán", Sub() OpenPage("THANHTOAN"))
            MenuButton("Thông báo", Sub() OpenPage("THONGBAO"))
        End If
        MenuButton("Đăng xuất", Sub() Close())
        grid.Dock = DockStyle.Fill
        grid.ReadOnly = True
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.MultiSelect = False
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells
        grid.BackgroundColor = Color.White
        grid.BorderStyle = BorderStyle.None
        grid.RowHeadersVisible = False
        grid.RowTemplate.Height = 34
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersDefaultCellStyle.BackColor = Navy
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        grid.ColumnHeadersHeight = 38
        grid.AlternatingRowsDefaultCellStyle.BackColor = Pale
        actions.Dock = DockStyle.Top
        actions.Height = 58
        AddHandler search.TextChanged, Sub() FilterRows()
        AddHandler Shown, Sub() Dashboard()
    End Sub
    Private Sub MenuButton(caption As String, work As Action)
        Dim b = Btn(caption, Navy)
        b.Width = 185
        b.Height = 39
        b.TextAlign = ContentAlignment.MiddleLeft
        AddHandler b.Click, Sub() work()
        nav.Controls.Add(b)
    End Sub
    Private Sub Dashboard()
        Try
            body.Controls.Clear()
            current = ""
            Dim cards As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .AutoScroll = True}
            Dim items As String() = If(admin, New String() {"CHUYENBAY", "HANHKHACH", "SANBAY", "VE", "DATVE", "MAYBAY"}, New String() {"VE", "DATVE", "CHUYENBAY", "THONGBAO"})
            For Each key As String In items
                Dim sql = "SELECT COUNT(*) FROM " & key
                If Not admin AndAlso key = "DATVE" Then sql &= " WHERE IDHK=@id"
                If Not admin AndAlso key = "VE" Then sql &= " WHERE IDDV IN (SELECT IDDV FROM DATVE WHERE IDHK=@id)"
                Dim count = Query(sql, P("@id", customerId)).Rows(0)(0).ToString()
                Dim card As New Panel With {.Size = New Size(225, 130), .BackColor = Color.White, .Margin = New Padding(8)}
                Dim t = L(names(key), 13, True)
                t.Location = New Point(18, 18)
                Dim number = L(count, 30, True)
                number.ForeColor = Blue
                number.Location = New Point(18, 53)
                card.Controls.Add(t)
                card.Controls.Add(number)
                cards.Controls.Add(card)
            Next
            body.Controls.Add(cards)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub OpenPage(key As String)
        Try
            If Not names.ContainsKey(key) Then Return
            Dim sql = "SELECT * FROM " & key
            If key = "TAIKHOAN" Then sql = "SELECT IDTK,Username,Vaitro,IDHK,HoatDong FROM TAIKHOAN"
            If Not admin Then
                Select Case key
                    Case "HANHKHACH", "DATVE"
                        sql &= " WHERE IDHK=@id"
                    Case "VE", "THANHTOAN"
                        sql &= " WHERE IDDV IN (SELECT IDDV FROM DATVE WHERE IDHK=@id)"
                    Case "CHUYENBAY", "THONGBAO"
                    Case Else
                        Return
                End Select
            End If
            source = Query(sql, P("@id", customerId))
            current = key
            body.Controls.Clear()
            actions.Controls.Clear()
            search.Text = ""
            search.Width = 210
            search.Margin = New Padding(4, 10, 8, 0)
            actions.Controls.Add(L(names(key), 15, True))
            actions.Controls.Add(search)
            AddAction("Làm mới", Sub() OpenPage(key))
            If admin Then
                If key = "TAIKHOAN" Then
                    AddAction("Khóa / mở", Sub() ToggleAccount())
                    AddAction("Cấp tài khoản", Sub() CreateAccount())
                ElseIf key = "THANHTOAN" Then
                    AddAction("Xác nhận thu", Sub() Pay())
                ElseIf key <> "VE" AndAlso key <> "DATVE" AndAlso key <> "THANHTOAN" Then
                    AddAction("Thêm", Sub() EditRow(False))
                    AddAction("Sửa", Sub() EditRow(True))
                    AddAction("Xóa", Sub() DeleteRow(), Color.Firebrick)
                End If
            End If
            If Not admin AndAlso key = "CHUYENBAY" Then AddAction("Đặt vé", Sub() Book())
            grid.DataSource = source.DefaultView
            body.Controls.Add(grid)
            body.Controls.Add(actions)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Lỗi tải dữ liệu")
        End Try
    End Sub
    Private Sub AddAction(caption As String, work As Action, Optional buttonColor As Color = Nothing)
        Dim b = Btn(caption, buttonColor)
        b.Width = 105
        AddHandler b.Click, Sub() work()
        actions.Controls.Add(b)
    End Sub
    Private Sub FilterRows()
        If source Is Nothing Then Return
        Dim term = search.Text.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        Try
            source.DefaultView.RowFilter = If(term = "", "", String.Join(" OR ", source.Columns.Cast(Of DataColumn)().Select(Function(c) "CONVERT([" & c.ColumnName & "], 'System.String') LIKE '%" & term & "%'")))
        Catch ex As EvaluateException
            source.DefaultView.RowFilter = ""
        End Try
    End Sub
    Private Function Selected() As DataRowView
        If grid.CurrentRow Is Nothing Then Return Nothing
        Return TryCast(grid.CurrentRow.DataBoundItem, DataRowView)
    End Function
    Private Sub Execute(sql As String, args As IEnumerable(Of SqlParameter))
        Using cn As SqlConnection = Connection(), cmd As New SqlCommand(sql, cn)
            cmd.Parameters.AddRange(args.ToArray())
            cn.Open()
            If cmd.ExecuteNonQuery() = 0 Then Throw New Exception("Không tìm thấy bản ghi.")
        End Using
    End Sub
    Private Sub ToggleAccount()
        If Not admin OrElse current <> "TAIKHOAN" Then Return
        Dim row = Selected()
        If row Is Nothing Then Return
        If CStr(row("Vaitro")) = "ADMIN" Then
            MessageBox.Show("Không khóa tài khoản ADMIN từ màn hình này.")
            Return
        End If
        Try
            Execute("UPDATE TAIKHOAN SET HoatDong=CASE WHEN HoatDong=1 THEN 0 ELSE 1 END WHERE IDTK=@id", {P("@id", row(0))})
            OpenPage(current)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub Pay()
        If Not admin OrElse current <> "THANHTOAN" Then Return
        Dim row = Selected()
        If row Is Nothing OrElse MessageBox.Show("Xác nhận đã nhận tiền tại quầy?", "Thanh toán demo", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Execute("UPDATE THANHTOAN SET TRANGTHAI=N'Đã thanh toán',NGAYTT=SYSDATETIME() WHERE IDTT=@id AND NGAYTT IS NULL", {P("@id", row(0))})
            OpenPage(current)
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Sub CreateAccount()
        If Not admin OrElse current <> "TAIKHOAN" Then Return
        Try
            Dim people = Query("SELECT IDHK,TENHK FROM HANHKHACH WHERE NOT EXISTS(SELECT 1 FROM TAIKHOAN t WHERE t.IDHK=HANHKHACH.IDHK)")
            If people.Rows.Count = 0 Then
                MessageBox.Show("Hãy thêm hành khách chưa có tài khoản trước.")
                Return
            End If
            Using dialog As New Form With {.Text = "Cấp tài khoản khách hàng", .Size = New Size(480, 300), .StartPosition = FormStartPosition.CenterParent, .Font = Font}
                Dim fields As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .Padding = New Padding(16)}
                Dim combo As New ComboBox With {.Width = 410, .DropDownStyle = ComboBoxStyle.DropDownList, .DataSource = people, .DisplayMember = "TENHK", .ValueMember = "IDHK"}
                Dim u As New TextBox With {.Width = 410}
                Dim pw As New TextBox With {.Width = 410, .UseSystemPasswordChar = True}
                fields.Controls.Add(L("Hành khách", 11))
                fields.Controls.Add(combo)
                fields.Controls.Add(L("Tên đăng nhập", 11))
                fields.Controls.Add(u)
                fields.Controls.Add(L("Mật khẩu ban đầu", 11))
                fields.Controls.Add(pw)
                Dim save = Btn("Tạo tài khoản")
                fields.Controls.Add(save)
                dialog.Controls.Add(fields)
                AddHandler save.Click, Sub()
                                           Try
                                               If u.Text.Trim().Length = 0 OrElse pw.Text.Length < 6 Then Throw New Exception("Nhập tên đăng nhập và mật khẩu từ 6 ký tự.")
                                               Dim bytes(15) As Byte
                                               Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
                                                   rng.GetBytes(bytes)
                                               End Using
                                               Dim salt = BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant()
                                               Execute("INSERT TAIKHOAN(Username,PasswordHash,Salt,Vaitro,IDHK) VALUES(@u,@h,@s,'CUSTOMER',@id)", {P("@u", u.Text.Trim()), P("@h", Hash(pw.Text, salt)), P("@s", salt), P("@id", combo.SelectedValue)})
                                               dialog.DialogResult = DialogResult.OK
                                           Catch ex As Exception
                                               MessageBox.Show(ex.Message)
                                           End Try
                                       End Sub
                If dialog.ShowDialog(Me) = DialogResult.OK Then OpenPage(current)
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub
    Private Function CanEdit() As Boolean
        Return admin AndAlso names.ContainsKey(current) AndAlso Not {"TAIKHOAN", "VE", "DATVE", "THANHTOAN"}.Contains(current)
    End Function
    Private Sub EditRow(update As Boolean)
        If Not CanEdit() Then Return
        Dim row = Selected()
        If update AndAlso row Is Nothing Then Return
        Dim cols = source.Columns.Cast(Of DataColumn)().Skip(1).ToArray()
        Using dialog As New Form With {.Text = If(update, "Cập nhật", "Thêm mới"), .Size = New Size(560, 620), .StartPosition = FormStartPosition.CenterParent, .Font = Font, .BackColor = Color.White}
            Dim fields As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .FlowDirection = FlowDirection.TopDown, .WrapContents = False, .AutoScroll = True, .Padding = New Padding(20)}
            Dim inputs As New List(Of TextBox)
            For Each c In cols
                fields.Controls.Add(L(c.ColumnName & If(c.DataType Is GetType(DateTime), " (yyyy-MM-dd HH:mm)", ""), 10, True))
                Dim t As New TextBox With {.Width = 470}
                If update AndAlso Not Convert.IsDBNull(row(c.ColumnName)) Then
                    t.Text = If(c.DataType Is GetType(DateTime), Convert.ToDateTime(row(c.ColumnName)).ToString("yyyy-MM-dd HH:mm"), Convert.ToString(row(c.ColumnName), System.Globalization.CultureInfo.InvariantCulture))
                End If
                fields.Controls.Add(t)
                inputs.Add(t)
            Next
            Dim save = Btn("Lưu dữ liệu")
            fields.Controls.Add(save)
            dialog.Controls.Add(fields)
            AddHandler save.Click, Sub()
                                       Try
                                           Dim pars As New List(Of SqlParameter)
                                           For i As Integer = 0 To cols.Length - 1
                                               Dim v As Object
                                               If cols(i).DataType Is GetType(DateTime) Then
                                                   v = DateTime.Parse(inputs(i).Text, System.Globalization.CultureInfo.InvariantCulture)
                                               Else
                                                   v = Convert.ChangeType(inputs(i).Text.Trim(), cols(i).DataType, System.Globalization.CultureInfo.InvariantCulture)
                                               End If
                                               pars.Add(P("@p" & i.ToString(System.Globalization.CultureInfo.InvariantCulture), v))
                                           Next
                                           Dim assignments = cols.Select(Function(c, i) "[" & c.ColumnName & "]=@p" & i)
                                           Dim sql As String
                                           If update Then
                                               sql = "UPDATE " & current & " SET " & String.Join(",", assignments) & " WHERE [" & source.Columns(0).ColumnName & "]=@id"
                                               pars.Add(P("@id", row(0)))
                                           Else
                                               sql = "INSERT INTO " & current & " (" & String.Join(",", cols.Select(Function(c) "[" & c.ColumnName & "]")) & ") VALUES (" & String.Join(",", pars.Select(Function(p) p.ParameterName)) & ")"
                                           End If
                                           Execute(sql, pars)
                                           dialog.DialogResult = DialogResult.OK
                                       Catch ex As Exception
                                           MessageBox.Show(ex.Message, "Không thể lưu")
                                       End Try
                                   End Sub
            If dialog.ShowDialog(Me) = DialogResult.OK Then OpenPage(current)
        End Using
    End Sub
    Private Sub DeleteRow()
        If Not CanEdit() Then Return
        Dim row = Selected()
        If row Is Nothing OrElse MessageBox.Show("Xóa bản ghi đã chọn?", "Xác nhận", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        Try
            Execute("DELETE FROM " & current & " WHERE [" & source.Columns(0).ColumnName & "]=@id", {P("@id", row(0))})
            OpenPage(current)
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Không thể xóa")
        End Try
    End Sub
    Private Sub Book()
        If admin OrElse current <> "CHUYENBAY" Then Return
        Dim row = Selected()
        If row Is Nothing Then Return
        Try
            Dim flight = Convert.ToInt32(row("IDCB"))
            Dim seats = Query("SELECT g.IDGHE, g.SOGHE + N' - ' + h.TENHV + N' - ' + CONVERT(nvarchar(30),h.GIAVE) AS Ten FROM GHE g JOIN HANGVE h ON h.IDHV=g.IDHV JOIN CHUYENBAY c ON c.IDMB=g.IDMB WHERE c.IDCB=@f AND c.TGXP>SYSDATETIME() AND c.TRANGTHAI=N'Dự kiến' AND NOT EXISTS(SELECT 1 FROM VE v WHERE v.IDCB=c.IDCB AND v.IDGHE=g.IDGHE)", P("@f", flight))
            If seats.Rows.Count = 0 Then
                MessageBox.Show("Không còn ghế hoặc chuyến bay không mở đặt vé.")
                Return
            End If
            Using dialog As New Form With {.Text = "Chọn ghế", .Size = New Size(440, 180), .StartPosition = FormStartPosition.CenterParent}
                Dim combo As New ComboBox With {.Dock = DockStyle.Top, .DropDownStyle = ComboBoxStyle.DropDownList, .DataSource = seats, .DisplayMember = "Ten", .ValueMember = "IDGHE"}
                Dim confirm = Btn("Xác nhận đặt vé")
                confirm.Dock = DockStyle.Bottom
                confirm.DialogResult = DialogResult.OK
                dialog.Controls.Add(combo)
                dialog.Controls.Add(confirm)
                If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
                Dim sql = "SET XACT_ABORT ON; BEGIN TRAN; DECLARE @price decimal(18,2); SELECT @price=h.GIAVE FROM GHE g JOIN HANGVE h ON g.IDHV=h.IDHV JOIN CHUYENBAY c WITH (UPDLOCK,HOLDLOCK) ON c.IDMB=g.IDMB WHERE c.IDCB=@f AND g.IDGHE=@g AND c.TGXP>SYSDATETIME() AND c.TRANGTHAI=N'Dự kiến'; IF @price IS NULL THROW 50002,N'Chuyến bay không hợp lệ',1; INSERT DATVE(IDHK) VALUES(@id); DECLARE @d int=CONVERT(int,SCOPE_IDENTITY()); INSERT VE(MAVE,IDDV,IDCB,IDGHE,GIAVE) VALUES(CONVERT(nvarchar(36),NEWID()),@d,@f,@g,@price); INSERT THANHTOAN(IDDV,SOTIEN,PHUONGTHUC,TRANGTHAI) VALUES(@d,@price,N'Tại quầy',N'Chưa thanh toán'); COMMIT;"
                Execute(sql, {P("@f", flight), P("@g", combo.SelectedValue), P("@id", customerId)})
                MessageBox.Show("Đặt vé thành công. Thanh toán tại quầy (demo).")
                OpenPage("VE")
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Không thể đặt vé")
        End Try
    End Sub
End Class
