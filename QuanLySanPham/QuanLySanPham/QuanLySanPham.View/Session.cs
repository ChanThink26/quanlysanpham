using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.View
{
    // Lưu tài khoản đang đăng nhập để các form phân quyền
    public static class Session
    {
        public static TaiKhoan TaiKhoanHienTai { get; set; }
        public static bool DaDangNhap => TaiKhoanHienTai != null;
        public static bool LaAdmin => TaiKhoanHienTai?.QuyenHan == "Admin";
    }
}
