using QuanLySanPham.DataAccess.Entities;

namespace QuanLySanPham.DataAccess
{
    public interface ITaiKhoanDAO
    {
        Task<TaiKhoan> GetByTenDNAsync(string tenDN);
    }
}
