# QUẢN LÝ THƯ VIỆN MINI – MƯỢN TRẢ SÁCH (SQL Server + ADO.NET)

Ứng dụng C# Windows Forms, .NET Framework 4.8, giao diện MDI. Toàn bộ dữ liệu
lưu trong SQL Server (CSDL `QL_ThuVien`) và truy cập bằng ADO.NET. Mọi danh sách
trên giao diện hiển thị bằng `DataGridView`.

## 1. Chuẩn bị và chạy

1. Mở **SQL Server Management Studio (SSMS)**, mở `Database/QL_ThuVien.sql` và chạy
   (F5). Script tự xóa rồi tạo lại CSDL nên chạy được nhiều lần liên tiếp.
2. Mở `ThuVienMini.sln` bằng **Visual Studio 2022** (workload *.NET desktop
   development* + *.NET Framework 4.8 targeting pack*).
3. Kiểm tra chuỗi kết nối `QLConn` trong `ThuVienMini/App.config`. Mặc định trỏ tới
   `DESKTOP-2KVRLE9\SQLEXPRESS` dùng Windows Authentication. Sửa `Data Source`
   cho đúng tên SQL Server của máy (ví dụ `(localdb)\MSSQLLocalDB` hoặc `.\SQLEXPRESS`).
4. Nhấn **F5**. Nếu kết nối CSDL lỗi, chương trình báo lý do và thoát.
5. Đăng nhập bằng tài khoản mẫu bên dưới.

| Tài khoản | Mật khẩu | Vai trò |
|---|---|---|
| admin | admin123 | Admin |
| thuthu01 | thuthu123 | NhanVien |

Mật khẩu **không lưu dạng rõ**: CSDL chỉ lưu cột `PasswordHash` (SHA-256, 64 ký tự
hex in hoa). Khi đăng nhập, mật khẩu nhập vào được băm rồi so với CSDL bằng câu
lệnh tham số hóa.

## 2. Kiến trúc mã nguồn

| Tầng | Tệp | Vai trò |
|---|---|---|
| Entities | `Entities/Sach.cs`, `PhieuMuon.cs`, `TaiKhoan.cs`, `Enums.cs`, `MuonVuotHanMucException.cs` | Lớp thực thể + `FromRow(DataRow)` |
| Helpers | `Helpers/MatKhauHelper.cs` | Băm SHA-256 khớp `HASHBYTES('SHA2_256', ..., 2)` |
| Helpers | `Helpers/Validator.cs` | Chuẩn hóa tên, kiểm tra mã/username/email, tính phạt |
| Helpers | `Helpers/SuKien.cs` | Phát sự kiện để các form MDI tự làm mới |
| DAL | `DAL/DatabaseHelper.cs` | `GetConnection`, `ExecuteNonQuery/Scalar`, `GetDataTable`, bản dùng `SqlTransaction`, dịch `SqlException` sang tiếng Việt |
| DAL | `DAL/TaiKhoanDAL.cs`, `SachDAL.cs`, `PhieuMuonDAL.cs` | Toàn bộ câu SQL; truyền giá trị qua `SqlParameter` (không nối chuỗi) |
| Forms | `Forms/frmDangNhap.cs`, `frmDangKy.cs`, `frmMain.cs`, `frmSach.cs`, `frmMuonTra.cs`, `frmBaoCao.cs`, `Ui.cs` | Giao diện; **không chứa câu SQL nào** |

Chuỗi kết nối chỉ nằm trong `App.config` (không viết cứng trong mã). Mọi
`SqlConnection`, `SqlCommand`, `SqlDataAdapter` đặt trong khối `using`.

## 3. Chức năng theo đề (P1–P5)

- **P1 – SQL:** `Database/QL_ThuVien.sql` tạo 3 bảng với ràng buộc đặt tên rõ
  (`CK_Sach_NamXB`, `FK_PhieuMuon_Sach`, …). `HanTra` là cột tính
  `DATEADD(DAY, 14, NgayMuon)`. Dữ liệu mẫu: 2 tài khoản, 8 đầu sách (đủ 4 thể loại,
  S005 hết bản), 10 phiếu (thẻ `22010456` giữ 3 cuốn chưa trả, có phiếu quá hạn và
  phiếu đã trả). Cuối script có khối INSERT sai cố ý (đang comment) để chụp lỗi CHECK/khóa ngoại.
- **P2 – ADO.NET:** `App.config` (QLConn, Windows Auth) + tầng DAL tham số hóa.
- **P3 – Đăng nhập / đăng ký / MDI:** đăng nhập tham số hóa, khóa 30 giây sau 3 lần
  sai; `frmDangKy` tự sinh mã `TKxxx`, kiểm tra trùng username/email, vai trò luôn
  `NhanVien`. `frmMain` MDI: MenuStrip, ToolStrip, StatusStrip (người dùng, form,
  số đầu sách, tên CSDL, đồng hồ). NhanVien chỉ xem danh mục, vẫn được mượn–trả.
- **P4 – `frmSach` (DataGridView):** thêm/sửa/xóa qua DAL + `ErrorProvider`; tìm theo
  tên/tác giả và lọc thể loại bằng `RowFilter`; sắp xếp theo cột; sách hết bản màu xám;
  không xóa/giảm số lượng dưới số bản đang cho mượn.
- **P5 – `frmMuonTra`:** lập phiếu và trả sách trong `SqlTransaction`; mỗi thẻ tối đa
  3 cuốn và không mượn trùng đầu sách (`MuonVuotHanMucException`); phạt 5.000 đ/ngày,
  tối đa 200.000 đ; phiếu quá hạn màu đỏ. `frmBaoCao` liệt kê phiếu quá hạn kèm phạt tạm tính.

## 4. Bộ kiểm thử theo đề (thao tác trên giao diện)

| TC | Thao tác | Kết quả mong đợi |
|---|---|---|
| TC1 | Thêm sách mã `s01` | ErrorProvider báo sai mẫu, không thêm |
| TC2 | Thêm sách năm XB `2030` | Báo lỗi năm xuất bản |
| TC3 | Thẻ `22010456` (đang giữ 3 cuốn) mượn thêm | Cảnh báo vượt hạn mức, không lập phiếu |
| TC4 | Phiếu mượn 01/10/2026, trả 20/10/2026 | Hạn 15/10/2026, trễ 5 ngày, phạt 25.000 đ |
| TC5 | Phiếu mượn 01/08/2026, trả 20/10/2026 | Trễ 66 ngày, phạt tối đa 200.000 đ |
| TC6 | Nhập bạn đọc `  nguyễn  văn AN ` | Hiển thị `Nguyễn Văn An` |
| TC7 | Chạy script 2 lần liên tiếp | Lần 2 không lỗi, dữ liệu mẫu tạo lại |
| TC8 | SSMS: INSERT NamXB 2030; xóa S001 | Lỗi CHECK; lỗi khóa ngoại (547) |
| TC9 | Đăng ký username `ADMIN` | Báo trùng (không phân biệt hoa thường) |
| TC10 | Đăng ký mật khẩu `12345` / nhập lại sai | ErrorProvider báo lỗi, không lưu |
| TC11 | Đăng ký email `ha.tt@gmail` | Báo email sai định dạng |
| TC12 | Đăng ký hợp lệ rồi đăng nhập | Mã TKxxx, vai trò NhanVien, PasswordHash 64 hex |
| TC13 | Đăng nhập admin / admin123 | Thành công, StatusStrip hiện admin (Admin) |
| TC14 | Đăng nhập mật khẩu `' OR '1'='1` | Thất bại |
| TC15 | thuthu01 mở Quản lý đầu sách | Nút Thêm/Sửa/Xóa bị vô hiệu hóa |
| TC16 | Mượn rồi trả sách | SoLuongCon giảm 1 rồi tăng lại 1 |
| TC17 | Gõ dấu `'` vào ô tìm kiếm | Không lỗi, lưới không có dòng nào |

> Các ca liên quan ngày tháng (TC4, TC5) cần ngày hệ thống từ 20/10/2026 trở đi để
> khớp dữ liệu mẫu; TC2/TC8 dùng năm 2030 nên phải chạy trước năm 2030.
