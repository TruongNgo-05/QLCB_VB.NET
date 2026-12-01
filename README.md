# Flight Management – VB.NET WinForms

Bản viết lại luồng sử dụng từ đồ án VB3 (Quản lý chuyến bay), giữ VB.NET .NET Framework 4.8, SQL Server, tên solution WindowsApplication2.sln. Không dùng thư viện ngoài. Giao diện được xây dựng bằng code trong Program.vb, không dùng Designer cũ.

## Cài đặt
1. Cài Visual Studio 2022 với workload .NET desktop development và targeting pack .NET Framework 4.8; SQL Server Express 2016 SP1 trở lên + SSMS.
2. Nếu QLCHUYENBAY đã có dữ liệu: sao lưu database cũ rồi dùng một database trống. Có thể đổi tên database cũ sang tên khác bằng SSMS khi không có kết nối đang sử dụng. Hoặc đổi đồng thời tên database trong database.sql và App.config sang tên mới (ví dụ QLCHUYENBAY_NEW). Không xóa dữ liệu cũ. Script từ chối cài khi database có bảng; không có migration dữ liệu cũ.
3. Mở database.sql trong SSMS và Execute. Kiểm tra SELECT COUNT(*) FROM sys.tables trong database mới (12 bảng).
4. Mở WindowsApplication2.sln. App.config mặc định .\SQLEXPRESS và Windows Authentication; chỉnh tên server nếu khác.
5. Rebuild Solution, F5.

## Tài khoản demo
- admin / 123456
- customer01 / 123456
- customer02 / 123456

Admin: dashboard, CRUD hành khách/sân bay/hãng/máy bay/chuyến bay/hạng vé/ghế/thông báo; xem đặt vé và vé; xác nhận thanh toán tại quầy; cấp và khóa/mở tài khoản khách hàng. Các trường FK dùng ID số, xem ID trong bảng tương ứng. Customer: xem hồ sơ, chuyến bay, vé và đơn của mình, thanh toán, thông báo, đặt ghế còn trống. Giá bằng VND, dữ liệu minh họa. Chuyến bay mẫu được tạo sau ngày chạy script.

## Giới hạn
- Đây là app demo cục bộ, không có API, thanh toán thật, gửi email, hủy vé, hoặc đồng bộ hãng bay. Quyền ở tầng ứng dụng; tài khoản SQL Windows có thể truy cập trực tiếp database theo quyền SQL của nó. Không dùng mật khẩu mẫu khi triển khai.
- Kiểm tra tĩnh source và ZIP, chưa build/chạy trên Windows/SQL Server. Tên cột trong bảng và form nhập hiện dùng mã trường SQL; ID khóa ngoại nhập thủ công. Không giữ Designer cũ và không di chuyển dữ liệu cũ.

## Bản sửa cấu hình build
- Bật Option Infer, bổ sung cấu hình Debug/Release và Microsoft.Common.props.
- Sửa cập nhật trường bit HoatDong và bổ sung rollback SQL.
- Chạy BUILD.cmd nếu muốn build bằng MSBuild và lưu build.log để gửi khi có lỗi.
- Không cần chạy lại database.sql nếu đã có 12 bảng đúng schema.
- Chưa kiểm thử bằng compiler Windows; các form được tạo bằng code, không có Designer.
