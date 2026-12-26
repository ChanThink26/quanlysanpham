using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.Business
{
    public interface ITaiKhoanService
    {
        Task<TaiKhoan> DangNhapAsync(string tenDN, string matKhau);   // null nếu sai
        string BamMatKhau(string matKhau);
    }
}
