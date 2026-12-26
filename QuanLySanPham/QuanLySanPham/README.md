# Quản lý sản phẩm theo loại hàng

Ứng dụng WinForms C# (.NET 8) gồm ba project `View`, `Business` và `DataAccess` (mô hình three layer). Dữ liệu lưu trong MySQL qua EF Core Code First.

## Chạy ứng dụng
1. Mở `QuanLySanPham.sln` bằng Visual Studio 2022, chọn `QuanLySanPham.View` làm startup project.
2. Bật MySQL (XAMPP: Start MySQL). Sửa `Pwd=` ở **2 chỗ**: `QuanLySanPham.View/App.config` và chuỗi dự phòng trong `QuanLySanPham.DataAccess/AppDbContext.cs`.
3. Tạo CSDL: Tools > NuGet Package Manager > Package Manager Console, chọn Default project = `QuanLySanPham.DataAccess`, gõ `Update-Database`.
   Hoặc dòng lệnh: `dotnet ef database update --project QuanLySanPham.DataAccess --startup-project QuanLySanPham.View`
   Dự phòng: chạy file `Database/QuanLySanPham.sql` trong phpMyAdmin/Workbench.
4. F5. Cửa sổ chính mở hộp thoại **Đăng nhập**; các menu được bật sau khi đăng nhập.

## Tài khoản mẫu
| Tên đăng nhập | Mật khẩu | Quyền |
|---|---|---|
| admin | 123456 | Admin: dùng mọi chức năng |
| nhanvien | 123456 | NhanVien: xem/tìm sản phẩm, lập phiếu nhập; không sửa loại hàng, không xem báo cáo, không xóa phiếu |

## Đáp ứng yêu cầu
| Yêu cầu | Ở đâu |
|---|---|
| Dependency Injection | `Program.cs` đăng ký DAO, Service, Form; Form nhận Service qua constructor |
| Three layer | View → Business (`I...Service`) → DataAccess (`I...DAO`) → MySQL |
| Asynchronous | Mọi hàm DAO/Service trả `Task`, dùng `ToListAsync`, `SaveChangesAsync`; sự kiện form là `async void` + `await` |
| Transaction | `PhieuNhapDAO.AddAsync` và `DeleteAsync`: `BeginTransactionAsync` / `CommitAsync` / `RollbackAsync` |
| Thao tác nhiều bảng | Lập/xóa phiếu nhập: ghi `PhieuNhaps` + `ChiTietPhieuNhaps` và cập nhật tồn kho `SanPhams` |
| Thống kê / báo cáo | `ThongKeService` (LINQ GroupBy, Where, OrderBy, Take) + in bằng `PrintPreviewDialog`, xuất CSV |

## Quy ước nghiệp vụ
- Tồn kho của sản phẩm tăng khi lưu phiếu nhập, giảm khi xóa phiếu. Không xóa được phiếu nếu tồn kho hiện tại nhỏ hơn số đã nhập.
- Một phiếu có nhiều dòng, mỗi sản phẩm một dòng. Số phiếu do CSDL cấp khi lưu, phiếu lưu tên thủ kho đăng nhập.
- Không xóa loại hàng còn sản phẩm, không xóa sản phẩm đã có trong phiếu nhập.
